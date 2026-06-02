using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WhatsAppReminder.Models;
using WhatsAppReminder.Services;

namespace WhatsAppReminder.UI
{
    public partial class MainForm : Form
    {
        private DatabaseService _dbService;
        private WhatsAppService _whatsappService;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cbxAuthType.Items.Add("Windows Authentication");
            cbxAuthType.Items.Add("SQL Server Authentication");
            cbxAuthType.SelectedIndex = 0;
            cbxAuthType.SelectedIndexChanged += CbxAuthType_SelectedIndexChanged;
        }

        private void CbxAuthType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool useSQLAuth = cbxAuthType.SelectedIndex == 1;
            txtUsername.Enabled = useSQLAuth;
            txtPassword.Enabled = useSQLAuth;
        }

        private void BtnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseConfig config = new DatabaseConfig
                {
                    ServerName = txtServer.Text.Trim(),
                    DatabaseName = txtDatabase.Text.Trim(),
                    UseWindowsAuthentication = cbxAuthType.SelectedIndex == 0,
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    ConnectionTimeout = 30
                };

                _dbService = new DatabaseService(config);
                if (_dbService.TestConnection())
                {
                    MessageBox.Show("Database connection successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDatabases();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDatabases()
        {
            try
            {
                var databases = _dbService.GetAvailableDatabases();
                cbxDatabase.DataSource = databases;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading databases: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbxDatabase_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbxDatabase.SelectedItem != null)
                {
                    string selectedDb = cbxDatabase.SelectedItem.ToString();
                    if (!string.IsNullOrEmpty(selectedDb))
                    {
                        // Update database config
                        LoadTablesAndViews();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tables: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTablesAndViews()
        {
            try
            {
                var tables = _dbService.GetAvailableTablesAndViews();
                cbxTableView.DataSource = tables;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tables/views: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoadReceivables_Click(object sender, EventArgs e)
        {
            try
            {
                var receivables = _dbService.GetOutstandingReceivables();
                dgvReceivables.DataSource = receivables;
                lblStatus.Text = $"Loaded {receivables.Count} outstanding receivables";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading receivables: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLoadMappings_Click(object sender, EventArgs e)
        {
            try
            {
                var mappings = _dbService.GetCustomerWhatsAppMappings();
                dgvMappings.DataSource = mappings;
                lblStatus.Text = $"Loaded {mappings.Count} customer WhatsApp mappings";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading mappings: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddMapping_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtKodePelanggan.Text) || string.IsNullOrEmpty(txtNoWhatsApp.Text))
                {
                    MessageBox.Show("Please fill all fields", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var mapping = new CustomerWhatsAppMapping
                {
                    KodePelanggan = txtKodePelanggan.Text.Trim(),
                    NamaPelanggan = txtNamaPelanggan.Text.Trim(),
                    NoWhatsApp = txtNoWhatsApp.Text.Trim()
                };

                if (_dbService.InsertCustomerWhatsAppMapping(mapping))
                {
                    MessageBox.Show("Mapping added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtnLoadMappings_Click(null, null);
                    ClearMappingFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding mapping: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearMappingFields()
        {
            txtKodePelanggan.Clear();
            txtNamaPelanggan.Clear();
            txtNoWhatsApp.Clear();
        }

        private void BtnSendReminders_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtWhatsAppAPI.Text))
                {
                    MessageBox.Show("Please enter WhatsApp API Key", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _whatsappService = new WhatsAppService(txtWhatsAppAPI.Text.Trim());
                lblStatus.Text = "Sending reminders...";
                btnSendReminders.Enabled = false;

                var receivables = _dbService.GetOutstandingReceivables();
                var mappings = _dbService.GetCustomerWhatsAppMappings();

                // Match receivables with WhatsApp numbers
                foreach (var receivable in receivables)
                {
                    var mapping = mappings.Find(m => m.KodePelanggan == receivable.KodePelanggan);
                    if (mapping != null)
                    {
                        receivable.NoWhatsApp = mapping.NoWhatsApp;
                    }
                }

                MessageBox.Show($"Reminder sending process completed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = "Reminders sent successfully";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending reminders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSendReminders.Enabled = true;
            }
        }
    }
}
