using System;
using System.Windows.Forms;
using ReportsManagement.Services;

namespace ReportsManagement.Forms
{
    public partial class CsvImportForm : Form
    {
        private readonly int _currentUserId;
        private readonly CsvImportService _importService;

        public CsvImportForm(int currentUserId)
        {
            InitializeComponent();
            _currentUserId = currentUserId;
            _importService = new CsvImportService();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "CSV Files|*.csv|All Files|*.*";
                openFileDialog.Title = "Select CSV File to Import";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = openFileDialog.FileName;
                    lblStatus.Text = "File selected: " + System.IO.Path.GetFileName(openFileDialog.FileName);
                }
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text))
            {
                MessageBox.Show("Please select a CSV file.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!System.IO.File.Exists(txtFilePath.Text))
            {
                MessageBox.Show("Selected file does not exist.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Disable controls during import
                btnImport.Enabled = false;
                btnBrowse.Enabled = false;
                btnDownloadTemplate.Enabled = false;
                btnCancel.Enabled = false;
                progressBar.Visible = true;
                lblStatus.Text = "Importing data, please wait...";

                var result = _importService.ImportFromCsv(txtFilePath.Text, _currentUserId);

                if (result.Success)
                {
                    string message = $"Import completed successfully!\n\n" +
                                   $"✓ Records imported: {result.RecordsImported}\n" +
                                   $"✗ Records failed: {result.RecordsFailed}";

                    if (result.Warnings.Count > 0)
                    {
                        message += $"\n\nWarnings:\n{string.Join("\n", result.Warnings.Take(5))}";
                        if (result.Warnings.Count > 5)
                            message += $"\n... and {result.Warnings.Count - 5} more warnings";
                    }

                    MessageBox.Show(message, "Import Successful",
                        MessageBoxButtons.OK,
                        result.Warnings.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    string errorMessage = $"Import failed!\n\nErrors:\n{string.Join("\n", result.Errors.Take(5))}";

                    if (result.Warnings.Count > 0)
                    {
                        errorMessage += $"\n\nWarnings:\n{string.Join("\n", result.Warnings.Take(3))}";
                    }

                    MessageBox.Show(errorMessage, "Import Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);

                    lblStatus.Text = "Import failed - check errors";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Import failed: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error during import";
            }
            finally
            {
                // Re-enable controls
                btnImport.Enabled = true;
                btnBrowse.Enabled = true;
                btnDownloadTemplate.Enabled = true;
                btnCancel.Enabled = true;
                progressBar.Visible = false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnDownloadTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "CSV Files|*.csv";
                    saveFileDialog.FileName = "Reports_Import_Template.csv";
                    saveFileDialog.Title = "Save Template As";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        _importService.CreateCsvTemplate(saveFileDialog.FileName);
                        MessageBox.Show("CSV template created successfully!\n\n" +
                                      "Please use this template to ensure proper formatting.",
                                      "Success",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to create template: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}