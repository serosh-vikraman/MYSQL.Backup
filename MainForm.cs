using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using MySql.Data.MySqlClient;

namespace MySQLBackup
{
    public partial class MainForm : Form
    {
        private string _mysqlDumpPath = string.Empty;
        private string _mysqlExePath = string.Empty;
        private string _mysqlVersion = string.Empty;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Load defaults from App.config
            string defaultUser = ConfigurationManager.AppSettings["DefaultUsername"];
            if (!string.IsNullOrEmpty(defaultUser))
            {
                txtUsername.Text = defaultUser;
            }

            string defaultPass = ConfigurationManager.AppSettings["DefaultPassword"];
            if (!string.IsNullOrEmpty(defaultPass))
            {
                txtPassword.Text = defaultPass;
            }

            string defaultBackupFolder = ConfigurationManager.AppSettings["DefaultBackupFolder"];
            if (!string.IsNullOrEmpty(defaultBackupFolder))
            {
                txtBackupFolder.Text = defaultBackupFolder;
            }

            LogStatus("Application started.");
            DetectMySQL();

            if (!string.IsNullOrEmpty(_mysqlDumpPath))
            {
                string mysqlPath = _mysqlDumpPath.Replace("mysqldump.exe", "mysql.exe");
                if (File.Exists(mysqlPath))
                {
                    _mysqlExePath = mysqlPath;
                    LogStatus($"Found mysql.exe at: {_mysqlExePath}");
                }
            }
        }

        private void LogStatus(string message, bool isError = false)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.Invoke(new Action(() => LogStatus(message, isError)));
                return;
            }

            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = isError ? Color.Red : Color.Black;
            rtbLog.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
            rtbLog.SelectionColor = rtbLog.ForeColor;
            rtbLog.ScrollToCaret();
        }

        private void DetectMySQL()
        {
            LogStatus("Detecting MySQL installation...");
            try
            {
                // 1. Try to find MySQL service using WMI
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Service WHERE Name LIKE '%mysql%'"))
                {
                    foreach (ManagementObject service in searcher.Get())
                    {
                        string pathName = service["PathName"]?.ToString();
                        if (!string.IsNullOrEmpty(pathName))
                        {
                            // Example pathName: "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqld.exe" --defaults-file=...
                            Match match = Regex.Match(pathName, "(?i)\"?([^\"]*mysqld(?:-nt)?\\.exe)\"?");
                            if (match.Success)
                            {
                                string mysqldPath = match.Groups[1].Value;
                                string binPath = Path.GetDirectoryName(mysqldPath);
                                if (binPath != null)
                                {
                                    string dumpPath = Path.Combine(binPath, "mysqldump.exe");
                                    if (File.Exists(dumpPath))
                                    {
                                        _mysqlDumpPath = dumpPath;
                                        LogStatus($"Found mysqldump via Service at: {dumpPath}");
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }

                // 2. Try to find MySQL in Registry
                string[] registryKeys = new[]
                {
                    @"SOFTWARE\MySQL AB",
                    @"SOFTWARE\Wow6432Node\MySQL AB"
                };

                foreach (var keyPath in registryKeys)
                {
                    using (RegistryKey baseKey = Registry.LocalMachine.OpenSubKey(keyPath))
                    {
                        if (baseKey != null)
                        {
                            foreach (string subKeyName in baseKey.GetSubKeyNames())
                            {
                                using (RegistryKey subKey = baseKey.OpenSubKey(subKeyName))
                                {
                                    string location = subKey?.GetValue("Location")?.ToString();
                                    if (!string.IsNullOrEmpty(location))
                                    {
                                        string dumpPath = Path.Combine(location, "bin", "mysqldump.exe");
                                        if (File.Exists(dumpPath))
                                        {
                                            _mysqlDumpPath = dumpPath;
                                            LogStatus($"Found mysqldump via Registry at: {dumpPath}");
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                // 3. Fallback to common paths
                string[] commonPaths = new[]
                {
                    @"C:\Program Files\MySQL",
                    @"C:\Program Files (x86)\MySQL",
                    @"C:\xampp\mysql\bin"
                };

                foreach (var basePath in commonPaths)
                {
                    if (Directory.Exists(basePath))
                    {
                        if (basePath.EndsWith("bin", StringComparison.OrdinalIgnoreCase))
                        {
                            string dumpPath = Path.Combine(basePath, "mysqldump.exe");
                            if (File.Exists(dumpPath))
                            {
                                _mysqlDumpPath = dumpPath;
                                LogStatus($"Found mysqldump in common path at: {dumpPath}");
                                return;
                            }
                        }
                        else
                        {
                            foreach (var dir in Directory.GetDirectories(basePath))
                            {
                                string dumpPath = Path.Combine(dir, "bin", "mysqldump.exe");
                                if (File.Exists(dumpPath))
                                {
                                    _mysqlDumpPath = dumpPath;
                                    LogStatus($"Found mysqldump in common path at: {dumpPath}");
                                    return;
                                }
                            }
                        }
                    }
                }

                LogStatus("Warning: Failed to automatically detect mysqldump.exe. Please ensure MySQL is installed and added to PATH or you select it manually.", true);
                if (!string.IsNullOrEmpty(_mysqlDumpPath))
                {
                    string mysqlPath = _mysqlDumpPath.Replace("mysqldump", "mysql");
                    if (File.Exists(mysqlPath))
                    {
                        _mysqlExePath = mysqlPath;
                        LogStatus($"Found mysql at: {_mysqlExePath}");
                    }
                }
            }
            catch (Exception ex)
            {
                LogStatus($"Error detecting MySQL: {ex.Message}", true);
            }
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Please enter a username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnConnect.Enabled = false;
            cmbDatabases.Items.Clear();
            LogStatus("Connecting to MySQL server...");

            try
            {
                // SslMode=none is often required for older MySQL versions or simple localhost connections
                string connStr = $"Server=127.0.0.1;Uid={user};Pwd={pass};SslMode=none;";

                using (var conn = new MySqlConnection(connStr))
                {
                    await conn.OpenAsync();
                    LogStatus("Connected to MySQL server successfully.");

                    // Get server version
                    _mysqlVersion = conn.ServerVersion;
                    LogStatus($"MySQL Server Version: {_mysqlVersion}");

                    using (var cmd = new MySqlCommand("SHOW DATABASES;", conn))
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string dbName = reader.GetString(0);
                            if (!dbName.Equals("information_schema", StringComparison.OrdinalIgnoreCase) &&
                                !dbName.Equals("performance_schema", StringComparison.OrdinalIgnoreCase) &&
                                !dbName.Equals("mysql", StringComparison.OrdinalIgnoreCase) &&
                                !dbName.Equals("sys", StringComparison.OrdinalIgnoreCase))
                            {
                                cmbDatabases.Items.Add(dbName);
                            }
                        }
                    }

                    if (cmbDatabases.Items.Count > 0)
                    {
                        string defaultDb = ConfigurationManager.AppSettings["DefaultDatabase"];
                        if (!string.IsNullOrEmpty(defaultDb) && cmbDatabases.Items.Contains(defaultDb))
                        {
                            cmbDatabases.SelectedItem = defaultDb;
                        }
                        else
                        {
                            cmbDatabases.SelectedIndex = 0;
                        }
                        LogStatus($"Loaded {cmbDatabases.Items.Count} databases.");
                    }
                    else
                    {
                        LogStatus("No user databases found.", true);
                    }
                }
            }
            catch (Exception ex)
            {
                LogStatus($"Connection failed: {ex.Message}", true);
                MessageBox.Show($"Connection failed:\n{ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConnect.Enabled = true;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select target folder for backup file";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtBackupFolder.Text = fbd.SelectedPath;
                }
            }
        }

        private async void btnBackup_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_mysqlDumpPath))
            {
                LogStatus("mysqldump.exe not found. Checking system PATH...", true);
                
                // Final attempt: check if mysqldump is in PATH
                if (!IsMysqlDumpInPath())
                {
                    MessageBox.Show("mysqldump.exe was not detected automatically. Please make sure MySQL is properly installed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else
                {
                    LogStatus("mysqldump.exe found in PATH.");
                    _mysqlDumpPath = "mysqldump";
                }
            }

            if (cmbDatabases.SelectedIndex == -1)
            {
                MessageBox.Show("Please connect and select a database first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dbName = cmbDatabases.SelectedItem.ToString();
            string targetFolder = txtBackupFolder.Text;

            if (string.IsNullOrEmpty(targetFolder) || !Directory.Exists(targetFolder))
            {
                MessageBox.Show("Please select a valid backup folder.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dateString = DateTime.Now.ToString("yyyy-MM-dd");
            string fileName = $"{dbName}_Backup_{dateString}.sql";
            string targetFilePath = Path.Combine(targetFolder, fileName);

            if (File.Exists(targetFilePath))
            {
                DialogResult result = MessageBox.Show($"Backup file '{fileName}' already exists in the target folder.\nDo you want to overwrite it?", "File Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }
            }

            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            // Build mysqldump arguments
            string args = $"--user=\"{user}\"";
            if (!string.IsNullOrEmpty(pass))
            {
                args += $" --password=\"{pass}\"";
            }

            if (chkProcedures.Checked) args += " --routines";
            if (chkTriggers.Checked) args += " --triggers";
            if (chkEvents.Checked) args += " --events";

            args += " --single-transaction";

            // Support across 5.1 -> 8.x: 
            // Older 5.1/5.5 often don't support modern args. 8.x might fail with column-statistics error when dumping from 5.7
            if (!string.IsNullOrEmpty(_mysqlVersion) && (_mysqlVersion.StartsWith("5.") || _mysqlVersion.StartsWith("8.")))
            {
                // --column-statistics introduced in MySQL 8. If dumping a MySQL 5.7+ server using MySQL 8.0 mysqldump, it might fail.
                // It's safe to disable it if mysqldump is 8.0 but server is unknown or 5.x.
                // However, without knowing mysqldump version exactly, it's safer to not include unless necessary.
                // For safety and compatibility from 5.1 to 8.x, standard args usually work fine.
            }

            // Database and Output file
            args += $" --databases \"{dbName}\" --result-file=\"{targetFilePath}\"";

            LogStatus($"Starting backup for database: {dbName}...");
            LogStatus($"Target file: {targetFilePath}");
            
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.MarqueeAnimationSpeed = 30;
            btnBackup.Enabled = false;
            lblStatus.Text = "In Progress...";
            lblStatus.ForeColor = Color.Blue;

            bool success = await Task.Run(() =>
            {
                try
                {
                    ProcessStartInfo procStartInfo = new ProcessStartInfo
                    {
                        FileName = _mysqlDumpPath,
                        Arguments = args,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using (Process process = Process.Start(procStartInfo))
                    {
                        // Some mysqldump output might go to stderr (like warnings regarding password on cli)
                        string errorOutput = process.StandardError.ReadToEnd();
                        process.WaitForExit();

                        if (process.ExitCode != 0)
                        {
                            // It's typical that warnings (like password usage warning) get printed to stderr, but exit code is 0.
                            // If exit code is not 0, it really failed.
                            this.Invoke(new Action(() => LogStatus($"mysqldump exited with code {process.ExitCode}.", true)));
                            this.Invoke(new Action(() => LogStatus($"Error Details: {errorOutput}", true)));
                            return false;
                        }

                        // Verify file size
                        FileInfo fi = new FileInfo(targetFilePath);
                        if (fi.Exists && fi.Length > 0)
                        {
                            return true;
                        }
                        else
                        {
                            this.Invoke(new Action(() => LogStatus("Backup file was created but it is empty. Potential issue.", true)));
                            if (!string.IsNullOrEmpty(errorOutput))
                                this.Invoke(new Action(() => LogStatus($"Error Details: {errorOutput}", true)));
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() => LogStatus($"Backup Error: {ex.Message}", true)));
                    return false;
                }
            });

            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Value = success ? 100 : 0;
            btnBackup.Enabled = true;

            if (success)
            {
                LogStatus($"Backup completed successfully: {fileName}");
                lblStatus.Text = "Success";
                lblStatus.ForeColor = Color.Green;
                MessageBox.Show($"Backup completed successfully!\n\nFile stored at:\n{targetFilePath}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblStatus.Text = "Failed";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show("Backup failed. Check the activity log for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnBrowseRestore_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Backup SQL File";
                ofd.Filter = "SQL Files (*.sql)|*.sql|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtRestoreFile.Text = ofd.FileName;
                }
            }
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_mysqlExePath))
            {
                MessageBox.Show("mysql.exe not found! Recovery process cannot proceed automatically.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sqlFile = txtRestoreFile.Text.Trim();
            if (string.IsNullOrEmpty(sqlFile) || !File.Exists(sqlFile))
            {
                MessageBox.Show("Please select a valid backup SQL file.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newDbName = txtNewDbName.Text.Trim();
            if (string.IsNullOrEmpty(newDbName))
            {
                MessageBox.Show("Please enter a new database name.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult msgRes = MessageBox.Show($"Are you sure you want to create a new database '{newDbName}' and restore data from the selected file into it?", "Confirm Restore", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (msgRes == DialogResult.No)
            {
                return;
            }

            string user = txtUsername.Text.Trim();
            string pass = txtRestorePassword.Text; // Use the specific restore password from the Restore Tab

            btnRestore.Enabled = false;
            LogStatus($"Starting Restore Process for '{newDbName}'...");
            lblStatus.Text = "Creating DB...";
            lblStatus.ForeColor = Color.Blue;
            progressBar.Style = ProgressBarStyle.Marquee;

            bool success = await Task.Run(() =>
            {
                try
                {
                    // 1. Create DataBase if not exists
                    string connStr = $"Server=127.0.0.1;Uid={user};Pwd={pass};SslMode=none;";
                    using (var conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        using (var cmd = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{newDbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", conn))
                        {
                            cmd.ExecuteNonQuery();
                            this.Invoke(new Action(() => LogStatus($"Database '{newDbName}' created successfully.")));
                        }
                    }

                    // 2. Invoke mysql.exe and pipe SQL file via stdin (most reliable method)
                    this.Invoke(new Action(() => LogStatus("Importing SQL structures and data via stdin pipe...")));
                    string args = $"--user=\"{user}\"";
                    if (!string.IsNullOrEmpty(pass))
                    {
                        args += $" --password=\"{pass}\"";
                    }
                    // --force: continue even if individual statement errors occur
                    // --database: set default context, but USE statements in dump may override it
                    args += $" --force --database=\"{newDbName}\"";

                    ProcessStartInfo procInfo = new ProcessStartInfo
                    {
                        FileName = _mysqlExePath,
                        Arguments = args,
                        RedirectStandardInput = true,
                        RedirectStandardError = true,
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using (Process proc = Process.Start(procInfo))
                    {
                        // Stream the SQL file, rewriting USE and CREATE DATABASE statements
                        // so all objects are created in the new database, not the original one.
                        using (System.IO.StreamReader reader = new System.IO.StreamReader(sqlFile, System.Text.Encoding.UTF8))
                        {
                            string line;
                            while ((line = reader.ReadLine()) != null)
                            {
                                string trimmed = line.TrimStart();

                                // Rewrite: USE `OldDbName`; -> USE `newDbName`;
                                if (trimmed.StartsWith("USE ", StringComparison.OrdinalIgnoreCase))
                                {
                                    line = $"USE `{newDbName}`;";
                                }
                                // Skip CREATE DATABASE statements from the dump (we already created it)
                                else if (trimmed.StartsWith("CREATE DATABASE", StringComparison.OrdinalIgnoreCase))
                                {
                                    line = $"-- (skipped CREATE DATABASE, using `{newDbName}` instead)";
                                }

                                proc.StandardInput.WriteLine(line);
                            }
                        }
                        proc.StandardInput.Close();

                        string errOut = proc.StandardError.ReadToEnd();
                        proc.WaitForExit();

                        if (proc.ExitCode != 0)
                        {
                            this.Invoke(new Action(() => LogStatus($"Restore failed with Exit Code: {proc.ExitCode}")));
                            if (!string.IsNullOrEmpty(errOut))
                            {
                                this.Invoke(new Action(() => LogStatus($"Restore Error: {errOut}", true)));
                            }
                            return false;
                        }

                        // Warnings (e.g. password warning) go to stderr but exit code = 0 = success
                        if (!string.IsNullOrEmpty(errOut))
                        {
                            this.Invoke(new Action(() => LogStatus($"Note (warnings): {errOut}")));
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    this.Invoke(new Action(() => LogStatus($"Restore Exception: {ex.Message}", true)));
                    return false;
                }
            });

            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Value = success ? 100 : 0;
            btnRestore.Enabled = true;

            if (success)
            {
                LogStatus("Restore process completed successfully!");
                lblStatus.Text = "Success";
                lblStatus.ForeColor = Color.Green;
                MessageBox.Show("Database successfully restored!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Refresh databases dropdown seamlessly
                btnConnect_Click(null, null);
            }
            else
            {
                lblStatus.Text = "Failed";
                lblStatus.ForeColor = Color.Red;
                MessageBox.Show("Restore failed dynamically. Check logs.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsMysqlDumpInPath()
        {
            try
            {
                ProcessStartInfo procStartInfo = new ProcessStartInfo
                {
                    FileName = "mysqldump",
                    Arguments = "--version",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(procStartInfo))
                {
                    process.WaitForExit();
                    return process.ExitCode == 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
