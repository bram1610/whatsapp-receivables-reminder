namespace WhatsAppReminder.UI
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageConfig = new System.Windows.Forms.TabPage();
            this.tabPageMappings = new System.Windows.Forms.TabPage();
            this.tabPageSend = new System.Windows.Forms.TabPage();

            // Tab Page 1: Database Configuration
            this.lblServer = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.cbxDatabase = new System.Windows.Forms.ComboBox();
            this.lblTableView = new System.Windows.Forms.Label();
            this.cbxTableView = new System.Windows.Forms.ComboBox();
            this.cbxAuthType = new System.Windows.Forms.ComboBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnLoadReceivables = new System.Windows.Forms.Button();
            this.dgvReceivables = new System.Windows.Forms.DataGridView();

            // Tab Page 2: Customer WhatsApp Mapping
            this.lblKodePelanggan = new System.Windows.Forms.Label();
            this.txtKodePelanggan = new System.Windows.Forms.TextBox();
            this.lblNamaPelanggan = new System.Windows.Forms.Label();
            this.txtNamaPelanggan = new System.Windows.Forms.TextBox();
            this.lblNoWhatsApp = new System.Windows.Forms.Label();
            this.txtNoWhatsApp = new System.Windows.Forms.TextBox();
            this.btnAddMapping = new System.Windows.Forms.Button();
            this.btnLoadMappings = new System.Windows.Forms.Button();
            this.dgvMappings = new System.Windows.Forms.DataGridView();

            // Tab Page 3: Send Reminders
            this.lblWhatsAppAPI = new System.Windows.Forms.Label();
            this.txtWhatsAppAPI = new System.Windows.Forms.TextBox();
            this.btnSendReminders = new System.Windows.Forms.Button();

            // Status Label
            this.lblStatus = new System.Windows.Forms.Label();

            // Tab Control
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblStatus);
            this.Name = "MainForm";
            this.Text = "WhatsApp Receivables Reminder";
            this.Load += new System.EventHandler(this.MainForm_Load);

            // Tab Pages Setup
            this.tabControl1.Controls.Add(this.tabPageConfig);
            this.tabControl1.Controls.Add(this.tabPageMappings);
            this.tabControl1.Controls.Add(this.tabPageSend);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 560);
            this.tabControl1.TabIndex = 0;

            // Status Label
            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 560);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(42, 13);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Ready";

            // Setup Tab Pages (simplified for brevity)
            SetupConfigTab();
            SetupMappingsTab();
            SetupSendTab();

            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void SetupConfigTab()
        {
            this.tabPageConfig.Controls.Add(this.lblServer);
            this.tabPageConfig.Controls.Add(this.txtServer);
            this.tabPageConfig.Controls.Add(this.lblDatabase);
            this.tabPageConfig.Controls.Add(this.cbxDatabase);
            this.tabPageConfig.Controls.Add(this.lblTableView);
            this.tabPageConfig.Controls.Add(this.cbxTableView);
            this.tabPageConfig.Controls.Add(this.cbxAuthType);
            this.tabPageConfig.Controls.Add(this.lblUsername);
            this.tabPageConfig.Controls.Add(this.txtUsername);
            this.tabPageConfig.Controls.Add(this.lblPassword);
            this.tabPageConfig.Controls.Add(this.txtPassword);
            this.tabPageConfig.Controls.Add(this.btnTestConnection);
            this.tabPageConfig.Controls.Add(this.btnLoadReceivables);
            this.tabPageConfig.Controls.Add(this.dgvReceivables);
            this.tabPageConfig.Name = "tabPageConfig";
            this.tabPageConfig.Text = "Database Configuration";
            this.tabPageConfig.UseVisualStyleBackColor = true;

            // Arrange controls
            this.lblServer.AutoSize = true;
            this.lblServer.Location = new System.Drawing.Point(10, 10);
            this.lblServer.Text = "Server:";

            this.txtServer.Location = new System.Drawing.Point(10, 30);
            this.txtServer.Width = 200;
            this.txtServer.Text = "localhost";

            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(10, 60);
            this.lblDatabase.Text = "Database:";

            this.cbxDatabase.Location = new System.Drawing.Point(10, 80);
            this.cbxDatabase.Width = 200;
            this.cbxDatabase.SelectedIndexChanged += CbxDatabase_SelectedIndexChanged;

            this.lblTableView.AutoSize = true;
            this.lblTableView.Location = new System.Drawing.Point(10, 110);
            this.lblTableView.Text = "Table/View:";

            this.cbxTableView.Location = new System.Drawing.Point(10, 130);
            this.cbxTableView.Width = 200;

            this.cbxAuthType.Location = new System.Drawing.Point(250, 30);
            this.cbxAuthType.Width = 150;

            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(250, 60);
            this.lblUsername.Text = "Username:";

            this.txtUsername.Location = new System.Drawing.Point(250, 80);
            this.txtUsername.Width = 150;
            this.txtUsername.Enabled = false;

            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(250, 110);
            this.lblPassword.Text = "Password:";

            this.txtPassword.Location = new System.Drawing.Point(250, 130);
            this.txtPassword.Width = 150;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Enabled = false;

            this.btnTestConnection.Location = new System.Drawing.Point(10, 160);
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.Click += BtnTestConnection_Click;

            this.btnLoadReceivables.Location = new System.Drawing.Point(120, 160);
            this.btnLoadReceivables.Text = "Load Receivables";
            this.btnLoadReceivables.Click += BtnLoadReceivables_Click;

            this.dgvReceivables.Location = new System.Drawing.Point(10, 190);
            this.dgvReceivables.Size = new System.Drawing.Size(760, 350);
            this.dgvReceivables.AutoGenerateColumns = true;
        }

        private void SetupMappingsTab()
        {
            this.tabPageMappings.Controls.Add(this.lblKodePelanggan);
            this.tabPageMappings.Controls.Add(this.txtKodePelanggan);
            this.tabPageMappings.Controls.Add(this.lblNamaPelanggan);
            this.tabPageMappings.Controls.Add(this.txtNamaPelanggan);
            this.tabPageMappings.Controls.Add(this.lblNoWhatsApp);
            this.tabPageMappings.Controls.Add(this.txtNoWhatsApp);
            this.tabPageMappings.Controls.Add(this.btnAddMapping);
            this.tabPageMappings.Controls.Add(this.btnLoadMappings);
            this.tabPageMappings.Controls.Add(this.dgvMappings);
            this.tabPageMappings.Name = "tabPageMappings";
            this.tabPageMappings.Text = "Customer WhatsApp Mapping";
            this.tabPageMappings.UseVisualStyleBackColor = true;

            this.lblKodePelanggan.AutoSize = true;
            this.lblKodePelanggan.Location = new System.Drawing.Point(10, 10);
            this.lblKodePelanggan.Text = "Kode Pelanggan:";

            this.txtKodePelanggan.Location = new System.Drawing.Point(10, 30);
            this.txtKodePelanggan.Width = 150;

            this.lblNamaPelanggan.AutoSize = true;
            this.lblNamaPelanggan.Location = new System.Drawing.Point(170, 10);
            this.lblNamaPelanggan.Text = "Nama Pelanggan:";

            this.txtNamaPelanggan.Location = new System.Drawing.Point(170, 30);
            this.txtNamaPelanggan.Width = 250;

            this.lblNoWhatsApp.AutoSize = true;
            this.lblNoWhatsApp.Location = new System.Drawing.Point(430, 10);
            this.lblNoWhatsApp.Text = "No. WhatsApp:";

            this.txtNoWhatsApp.Location = new System.Drawing.Point(430, 30);
            this.txtNoWhatsApp.Width = 140;

            this.btnAddMapping.Location = new System.Drawing.Point(10, 70);
            this.btnAddMapping.Text = "Add Mapping";
            this.btnAddMapping.Click += BtnAddMapping_Click;

            this.btnLoadMappings.Location = new System.Drawing.Point(100, 70);
            this.btnLoadMappings.Text = "Reload Mappings";
            this.btnLoadMappings.Click += BtnLoadMappings_Click;

            this.dgvMappings.Location = new System.Drawing.Point(10, 110);
            this.dgvMappings.Size = new System.Drawing.Size(760, 430);
            this.dgvMappings.AutoGenerateColumns = true;
        }

        private void SetupSendTab()
        {
            this.tabPageSend.Controls.Add(this.lblWhatsAppAPI);
            this.tabPageSend.Controls.Add(this.txtWhatsAppAPI);
            this.tabPageSend.Controls.Add(this.btnSendReminders);
            this.tabPageSend.Name = "tabPageSend";
            this.tabPageSend.Text = "Send Reminders";
            this.tabPageSend.UseVisualStyleBackColor = true;

            this.lblWhatsAppAPI.AutoSize = true;
            this.lblWhatsAppAPI.Location = new System.Drawing.Point(10, 10);
            this.lblWhatsAppAPI.Text = "WhatsApp API Key:";

            this.txtWhatsAppAPI.Location = new System.Drawing.Point(10, 30);
            this.txtWhatsAppAPI.Width = 400;
            this.txtWhatsAppAPI.UseSystemPasswordChar = true;

            this.btnSendReminders.Location = new System.Drawing.Point(10, 70);
            this.btnSendReminders.Text = "Send All Reminders";
            this.btnSendReminders.Size = new System.Drawing.Size(150, 40);
            this.btnSendReminders.Click += BtnSendReminders_Click;
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageConfig;
        private System.Windows.Forms.TabPage tabPageMappings;
        private System.Windows.Forms.TabPage tabPageSend;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.ComboBox cbxDatabase;
        private System.Windows.Forms.Label lblTableView;
        private System.Windows.Forms.ComboBox cbxTableView;
        private System.Windows.Forms.ComboBox cbxAuthType;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnLoadReceivables;
        private System.Windows.Forms.DataGridView dgvReceivables;
        private System.Windows.Forms.Label lblKodePelanggan;
        private System.Windows.Forms.TextBox txtKodePelanggan;
        private System.Windows.Forms.Label lblNamaPelanggan;
        private System.Windows.Forms.TextBox txtNamaPelanggan;
        private System.Windows.Forms.Label lblNoWhatsApp;
        private System.Windows.Forms.TextBox txtNoWhatsApp;
        private System.Windows.Forms.Button btnAddMapping;
        private System.Windows.Forms.Button btnLoadMappings;
        private System.Windows.Forms.DataGridView dgvMappings;
        private System.Windows.Forms.Label lblWhatsAppAPI;
        private System.Windows.Forms.TextBox txtWhatsAppAPI;
        private System.Windows.Forms.Button btnSendReminders;
        private System.Windows.Forms.Label lblStatus;
    }
}
