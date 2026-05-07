namespace MySQLBackup
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpCredentials = new System.Windows.Forms.GroupBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabBackup = new System.Windows.Forms.TabPage();
            this.tabRestore = new System.Windows.Forms.TabPage();

            this.grpBackupSettings = new System.Windows.Forms.GroupBox();
            this.chkEvents = new System.Windows.Forms.CheckBox();
            this.chkTriggers = new System.Windows.Forms.CheckBox();
            this.chkProcedures = new System.Windows.Forms.CheckBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtBackupFolder = new System.Windows.Forms.TextBox();
            this.lblBackupFolder = new System.Windows.Forms.Label();
            this.cmbDatabases = new System.Windows.Forms.ComboBox();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.btnBackup = new System.Windows.Forms.Button();
            
            this.grpRestoreSettings = new System.Windows.Forms.GroupBox();
            this.lblNewDbName = new System.Windows.Forms.Label();
            this.txtNewDbName = new System.Windows.Forms.TextBox();
            this.lblRestorePassword = new System.Windows.Forms.Label();
            this.txtRestorePassword = new System.Windows.Forms.TextBox();
            this.lblRestoreFile = new System.Windows.Forms.Label();
            this.txtRestoreFile = new System.Windows.Forms.TextBox();
            this.btnBrowseRestore = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();

            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatusLabel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.lblLog = new System.Windows.Forms.Label();
            
            this.grpCredentials.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabBackup.SuspendLayout();
            this.tabRestore.SuspendLayout();
            this.grpBackupSettings.SuspendLayout();
            this.grpRestoreSettings.SuspendLayout();
            this.SuspendLayout();

            // 1. Credentials Group (Global)
            this.grpCredentials.Controls.Add(this.btnConnect);
            this.grpCredentials.Controls.Add(this.txtPassword);
            this.grpCredentials.Controls.Add(this.lblPassword);
            this.grpCredentials.Controls.Add(this.txtUsername);
            this.grpCredentials.Controls.Add(this.lblUsername);
            this.grpCredentials.Location = new System.Drawing.Point(12, 12);
            this.grpCredentials.Name = "grpCredentials";
            this.grpCredentials.Size = new System.Drawing.Size(650, 70);
            this.grpCredentials.TabIndex = 0;
            this.grpCredentials.TabStop = false;
            this.grpCredentials.Text = "Common MySQL Credentials (For Fetching DBs)";

            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(15, 32);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(63, 15);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "Username:";

            this.txtUsername.Location = new System.Drawing.Point(85, 29);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(110, 23);
            this.txtUsername.TabIndex = 1;

            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(215, 32);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(60, 15);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "Password:";

            this.txtPassword.Location = new System.Drawing.Point(280, 29);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(150, 23);
            this.txtPassword.TabIndex = 3;

            this.btnConnect.Location = new System.Drawing.Point(460, 27);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(160, 27);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Connect && Detect";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);

            // Tab Control
            this.tabControl.Controls.Add(this.tabBackup);
            this.tabControl.Controls.Add(this.tabRestore);
            this.tabControl.Location = new System.Drawing.Point(12, 90);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(650, 230);
            this.tabControl.TabIndex = 1;

            // Tab Backup
            this.tabBackup.Controls.Add(this.grpBackupSettings);
            this.tabBackup.Controls.Add(this.btnBackup);
            this.tabBackup.Location = new System.Drawing.Point(4, 24);
            this.tabBackup.Name = "tabBackup";
            this.tabBackup.Padding = new System.Windows.Forms.Padding(3);
            this.tabBackup.Size = new System.Drawing.Size(642, 202);
            this.tabBackup.TabIndex = 0;
            this.tabBackup.Text = "Backup Database";
            this.tabBackup.UseVisualStyleBackColor = true;

            // grpBackupSettings
            this.grpBackupSettings.Controls.Add(this.chkEvents);
            this.grpBackupSettings.Controls.Add(this.chkTriggers);
            this.grpBackupSettings.Controls.Add(this.chkProcedures);
            this.grpBackupSettings.Controls.Add(this.btnBrowse);
            this.grpBackupSettings.Controls.Add(this.txtBackupFolder);
            this.grpBackupSettings.Controls.Add(this.lblBackupFolder);
            this.grpBackupSettings.Controls.Add(this.cmbDatabases);
            this.grpBackupSettings.Controls.Add(this.lblDatabase);
            this.grpBackupSettings.Location = new System.Drawing.Point(6, 6);
            this.grpBackupSettings.Name = "grpBackupSettings";
            this.grpBackupSettings.Size = new System.Drawing.Size(630, 140);
            this.grpBackupSettings.TabIndex = 0;
            this.grpBackupSettings.TabStop = false;
            this.grpBackupSettings.Text = "Configuration";

            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(15, 30);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(93, 15);
            this.lblDatabase.TabIndex = 0;
            this.lblDatabase.Text = "Select Database:";

            this.cmbDatabases.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDatabases.FormattingEnabled = true;
            this.cmbDatabases.Location = new System.Drawing.Point(120, 27);
            this.cmbDatabases.Name = "cmbDatabases";
            this.cmbDatabases.Size = new System.Drawing.Size(490, 23);
            this.cmbDatabases.TabIndex = 1;

            this.lblBackupFolder.AutoSize = true;
            this.lblBackupFolder.Location = new System.Drawing.Point(15, 70);
            this.lblBackupFolder.Name = "lblBackupFolder";
            this.lblBackupFolder.Size = new System.Drawing.Size(84, 15);
            this.lblBackupFolder.TabIndex = 2;
            this.lblBackupFolder.Text = "Backup Folder:";

            this.txtBackupFolder.Location = new System.Drawing.Point(120, 67);
            this.txtBackupFolder.Name = "txtBackupFolder";
            this.txtBackupFolder.Size = new System.Drawing.Size(405, 23);
            this.txtBackupFolder.TabIndex = 3;

            this.btnBrowse.Location = new System.Drawing.Point(535, 66);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 25);
            this.btnBrowse.TabIndex = 4;
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            this.chkProcedures.AutoSize = true;
            this.chkProcedures.Checked = true;
            this.chkProcedures.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkProcedures.Location = new System.Drawing.Point(18, 105);
            this.chkProcedures.Name = "chkProcedures";
            this.chkProcedures.Size = new System.Drawing.Size(167, 19);
            this.chkProcedures.TabIndex = 5;
            this.chkProcedures.Text = "Include Stored Procedures";
            this.chkProcedures.UseVisualStyleBackColor = true;

            this.chkTriggers.AutoSize = true;
            this.chkTriggers.Checked = true;
            this.chkTriggers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkTriggers.Location = new System.Drawing.Point(215, 105);
            this.chkTriggers.Name = "chkTriggers";
            this.chkTriggers.Size = new System.Drawing.Size(110, 19);
            this.chkTriggers.TabIndex = 6;
            this.chkTriggers.Text = "Include Triggers";
            this.chkTriggers.UseVisualStyleBackColor = true;

            this.chkEvents.AutoSize = true;
            this.chkEvents.Checked = true;
            this.chkEvents.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEvents.Location = new System.Drawing.Point(360, 105);
            this.chkEvents.Name = "chkEvents";
            this.chkEvents.Size = new System.Drawing.Size(103, 19);
            this.chkEvents.TabIndex = 7;
            this.chkEvents.Text = "Include Events";
            this.chkEvents.UseVisualStyleBackColor = true;

            // btnBackup
            this.btnBackup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackup.Location = new System.Drawing.Point(436, 155);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(200, 35);
            this.btnBackup.TabIndex = 2;
            this.btnBackup.Text = "Run Backup";
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);

            // Tab Restore
            this.tabRestore.Controls.Add(this.grpRestoreSettings);
            this.tabRestore.Controls.Add(this.btnRestore);
            this.tabRestore.Location = new System.Drawing.Point(4, 24);
            this.tabRestore.Name = "tabRestore";
            this.tabRestore.Padding = new System.Windows.Forms.Padding(3);
            this.tabRestore.Size = new System.Drawing.Size(642, 202);
            this.tabRestore.TabIndex = 1;
            this.tabRestore.Text = "Restore Database";
            this.tabRestore.UseVisualStyleBackColor = true;

            // grpRestoreSettings
            this.grpRestoreSettings.Controls.Add(this.lblNewDbName);
            this.grpRestoreSettings.Controls.Add(this.txtNewDbName);
            this.grpRestoreSettings.Controls.Add(this.lblRestorePassword);
            this.grpRestoreSettings.Controls.Add(this.txtRestorePassword);
            this.grpRestoreSettings.Controls.Add(this.lblRestoreFile);
            this.grpRestoreSettings.Controls.Add(this.txtRestoreFile);
            this.grpRestoreSettings.Controls.Add(this.btnBrowseRestore);
            this.grpRestoreSettings.Location = new System.Drawing.Point(6, 6);
            this.grpRestoreSettings.Name = "grpRestoreSettings";
            this.grpRestoreSettings.Size = new System.Drawing.Size(630, 140);
            this.grpRestoreSettings.TabIndex = 0;
            this.grpRestoreSettings.TabStop = false;
            this.grpRestoreSettings.Text = "Configuration";

            this.lblRestoreFile.AutoSize = true;
            this.lblRestoreFile.Location = new System.Drawing.Point(15, 30);
            this.lblRestoreFile.Name = "lblRestoreFile";
            this.lblRestoreFile.Size = new System.Drawing.Size(95, 15);
            this.lblRestoreFile.TabIndex = 0;
            this.lblRestoreFile.Text = "SQL Backup File:";

            this.txtRestoreFile.Location = new System.Drawing.Point(135, 27);
            this.txtRestoreFile.Name = "txtRestoreFile";
            this.txtRestoreFile.Size = new System.Drawing.Size(390, 23);
            this.txtRestoreFile.TabIndex = 1;

            this.btnBrowseRestore.Location = new System.Drawing.Point(535, 26);
            this.btnBrowseRestore.Name = "btnBrowseRestore";
            this.btnBrowseRestore.Size = new System.Drawing.Size(75, 25);
            this.btnBrowseRestore.TabIndex = 2;
            this.btnBrowseRestore.Text = "Browse...";
            this.btnBrowseRestore.UseVisualStyleBackColor = true;
            this.btnBrowseRestore.Click += new System.EventHandler(this.btnBrowseRestore_Click);

            this.lblNewDbName.AutoSize = true;
            this.lblNewDbName.Location = new System.Drawing.Point(15, 70);
            this.lblNewDbName.Name = "lblNewDbName";
            this.lblNewDbName.Size = new System.Drawing.Size(117, 15);
            this.lblNewDbName.TabIndex = 3;
            this.lblNewDbName.Text = "New Database Name:";

            this.txtNewDbName.Location = new System.Drawing.Point(135, 67);
            this.txtNewDbName.Name = "txtNewDbName";
            this.txtNewDbName.Size = new System.Drawing.Size(200, 23);
            this.txtNewDbName.TabIndex = 4;

            this.lblRestorePassword.AutoSize = true;
            this.lblRestorePassword.Location = new System.Drawing.Point(15, 105);
            this.lblRestorePassword.Name = "lblRestorePassword";
            this.lblRestorePassword.Size = new System.Drawing.Size(103, 15);
            this.lblRestorePassword.TabIndex = 5;
            this.lblRestorePassword.Text = "Restore Password:";

            this.txtRestorePassword.Location = new System.Drawing.Point(135, 102);
            this.txtRestorePassword.Name = "txtRestorePassword";
            this.txtRestorePassword.PasswordChar = '*';
            this.txtRestorePassword.Size = new System.Drawing.Size(200, 23);
            this.txtRestorePassword.TabIndex = 6;

            // btnRestore
            this.btnRestore.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestore.Location = new System.Drawing.Point(436, 155);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(200, 35);
            this.btnRestore.TabIndex = 2;
            this.btnRestore.Text = "Run Restore";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(12, 330);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(430, 20);
            this.progressBar.TabIndex = 3;

            this.lblStatusLabel.AutoSize = true;
            this.lblStatusLabel.Location = new System.Drawing.Point(12, 355);
            this.lblStatusLabel.Name = "lblStatusLabel";
            this.lblStatusLabel.Size = new System.Drawing.Size(42, 15);
            this.lblStatusLabel.TabIndex = 4;
            this.lblStatusLabel.Text = "Status:";

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(60, 354);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(45, 17);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Ready";

            this.lblLog.AutoSize = true;
            this.lblLog.Location = new System.Drawing.Point(12, 380);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(73, 15);
            this.lblLog.TabIndex = 7;
            this.lblLog.Text = "Activity Log:";

            this.rtbLog.BackColor = System.Drawing.Color.WhiteSmoke;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbLog.Location = new System.Drawing.Point(12, 400);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(650, 115);
            this.rtbLog.TabIndex = 6;
            this.rtbLog.Text = "";

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(674, 530);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblStatusLabel);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.grpCredentials);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MySQL Database Manager (Backup & Restore)";
            this.Load += new System.EventHandler(this.MainForm_Load);
            
            this.grpCredentials.ResumeLayout(false);
            this.grpCredentials.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabBackup.ResumeLayout(false);
            this.tabRestore.ResumeLayout(false);
            this.grpBackupSettings.ResumeLayout(false);
            this.grpBackupSettings.PerformLayout();
            this.grpRestoreSettings.ResumeLayout(false);
            this.grpRestoreSettings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpCredentials;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblUsername;

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabBackup;
        private System.Windows.Forms.TabPage tabRestore;

        private System.Windows.Forms.GroupBox grpBackupSettings;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.ComboBox cmbDatabases;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtBackupFolder;
        private System.Windows.Forms.Label lblBackupFolder;
        private System.Windows.Forms.CheckBox chkEvents;
        private System.Windows.Forms.CheckBox chkTriggers;
        private System.Windows.Forms.CheckBox chkProcedures;
        private System.Windows.Forms.Button btnBackup;

        private System.Windows.Forms.GroupBox grpRestoreSettings;
        private System.Windows.Forms.Label lblNewDbName;
        private System.Windows.Forms.TextBox txtNewDbName;
        private System.Windows.Forms.Label lblRestorePassword;
        private System.Windows.Forms.TextBox txtRestorePassword;
        private System.Windows.Forms.Label lblRestoreFile;
        private System.Windows.Forms.TextBox txtRestoreFile;
        private System.Windows.Forms.Button btnBrowseRestore;
        private System.Windows.Forms.Button btnRestore;

        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatusLabel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Label lblLog;
    }
}
