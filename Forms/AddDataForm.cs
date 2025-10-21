using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReportsManagement.Data;
using ReportsManagement.ExternalServicesAPI_s;
using ReportsManagement.Models;

namespace ReportsManagement.Forms
{
    public partial class AddDataForm : Form
    {
        private RepoDbContext dbContext;
        private string installationReportPath;
        private string ppmReportPath;
        private string serviceReportPath;
        private Report existingReport; // For editing
        private bool isEditMode = false; // Flag to track if we're editing
        private int currentUserId;

        public AddDataForm(int userId)
        {
            InitializeComponent();
            dbContext = new RepoDbContext();
            InitializePPMDropdown();
            currentUserId = userId;
            // Set default date to today
            dtpInstallationDate.Value = DateTime.Today;
        }

        // Constructor for edit mode
        public AddDataForm(Report reportToEdit, int userId) : this(userId)
        {
            existingReport = reportToEdit;
            isEditMode = true;
            PopulateFormData();
            this.Text = "Edit Report"; // Change form title for edit mode
        }

        private void PopulateFormData()
        {
            if (existingReport == null) return;

            // Populate all fields with existing data
            dtpInstallationDate.Value = existingReport.InstallationDate;
            txtDeviceEquipmentName.Text = existingReport.DeviceEquipmentName;
            txtManufacturersSno.Text = existingReport.ManufacturerSno ?? "";
            txtManufacturerName.Text = existingReport.ManufacturerName ?? "";
            txtModel.Text = existingReport.Model ?? "";
            txtClientName.Text = existingReport.ClientName;
            txtClientAddress.Text = existingReport.ClientAddress ?? "";
            txtClientContact.Text = existingReport.ClientContact ?? "";
            dtpWarrantyEndDate.Value = existingReport.WarrantyEndDate;

            // Set PPM dropdown
            if (existingReport.Ppm.HasValue)
            {
                PpmHelper.SetPPMComboBoxValue(cmbPPM, existingReport.Ppm.Value);
            }

            // Update file labels if files exist
            lblInstallationReport.Text = existingReport.FileInstallationReports != null ? "File attached" : "No file selected";
            lblPPMReport.Text = existingReport.FilePpmreports != null ? "File attached" : "No file selected";
            lblServiceReport.Text = existingReport.FileServiceReports != null ? "File attached" : "No file selected";
        }

        private void InitializePPMDropdown()
        {
            PpmHelper.InitializePPMComboBox(cmbPPM);
        }

        //private void InitializePPMDropdown()
        //{
        //    // Add items to the PPM dropdown
        //    cmbPPM.Items.Add("Select PPM Frequency");
        //    cmbPPM.Items.Add("Every 6 Months");
        //    cmbPPM.Items.Add("Every 12 Months");

        //    // Set default selection
        //    cmbPPM.SelectedIndex = 0;
        //}

        //private int? GetSelectedPPMValue()
        //{
        //    if (cmbPPM.SelectedIndex == 1) // "Every 6 Months"
        //        return PPM_6_MONTHS;
        //    else if (cmbPPM.SelectedIndex == 2) // "Every 12 Months"
        //        return PPM_12_MONTHS;
        //    else
        //        return null; // No selection or "Select PPM Frequency"
        //}

        private void btnBrowseInstallationReport_Click(object sender, EventArgs e)
        {
            installationReportPath = BrowseFile("Installation Report");
            lblInstallationReport.Text = string.IsNullOrEmpty(installationReportPath) ? "No file selected" : Path.GetFileName(installationReportPath);
        }

        private void btnBrowsePPMReport_Click(object sender, EventArgs e)
        {
            ppmReportPath = BrowseFile("PPM Report"); 
            lblPPMReport.Text = string.IsNullOrEmpty(ppmReportPath) ? "No file selected" : Path.GetFileName(ppmReportPath);
        }

        private void btnBrowseServiceReport_Click(object sender, EventArgs e)
        {
            serviceReportPath = BrowseFile("Service Report");
            lblServiceReport.Text = string.IsNullOrEmpty(serviceReportPath) ? "No file selected" : Path.GetFileName(serviceReportPath);
        }

        private string BrowseFile(string fileType)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "All Files (*.*)|*.*|PDF Files (*.pdf)|*.pdf|Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp";
                openFileDialog.FilterIndex = 2;
                openFileDialog.Title = $"Select {fileType}";
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    return openFileDialog.FileName;
                }
            }
            return null;
        }

        private byte[] ReadFileToByteArray(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return null;

            return File.ReadAllBytes(filePath);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDeviceEquipmentName.Text))
            {
                MessageBox.Show("Please enter Device/Equipment Name.");
                txtDeviceEquipmentName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Please enter Client Name.");
                txtClientName.Focus();
                return;
            }

            try
            {
                if (isEditMode && existingReport != null)
                {
                    // Update existing report
                    existingReport.InstallationDate = dtpInstallationDate.Value;
                    existingReport.DeviceEquipmentName = txtDeviceEquipmentName.Text;
                    existingReport.ManufacturerSno = string.IsNullOrWhiteSpace(txtManufacturersSno.Text) ? null : txtManufacturersSno.Text;
                    existingReport.ManufacturerName = string.IsNullOrWhiteSpace(txtManufacturerName.Text) ? null : txtManufacturerName.Text;
                    existingReport.Model = string.IsNullOrWhiteSpace(txtModel.Text) ? null : txtModel.Text;
                    existingReport.ClientName = txtClientName.Text;
                    existingReport.ClientAddress = string.IsNullOrWhiteSpace(txtClientAddress.Text) ? null : txtClientAddress.Text;
                    existingReport.ClientContact = string.IsNullOrWhiteSpace(txtClientContact.Text) ? null : txtClientContact.Text;
                    existingReport.WarrantyEndDate = dtpWarrantyEndDate.Value;
                    existingReport.Ppm = PpmHelper.GetPPMValueFromComboBox(cmbPPM);

                    // Only update files if new ones are selected
                    if (!string.IsNullOrEmpty(installationReportPath))
                        existingReport.FileInstallationReports = ReadFileToByteArray(installationReportPath);
                    if (!string.IsNullOrEmpty(ppmReportPath))
                        existingReport.FilePpmreports= ReadFileToByteArray(ppmReportPath);
                    if (!string.IsNullOrEmpty(serviceReportPath))
                        existingReport.FileServiceReports = ReadFileToByteArray(serviceReportPath);

                    existingReport.CreatedAt = DateTime.UtcNow;

                    dbContext.Reports.Update(existingReport);
                }
                else
                {
                    // Create new report with the current user ID
                    var newReport = new Report
                    {
                        InstallationDate = dtpInstallationDate.Value,
                        DeviceEquipmentName = txtDeviceEquipmentName.Text,
                        ManufacturerSno = string.IsNullOrWhiteSpace(txtManufacturersSno.Text) ? null : txtManufacturersSno.Text,
                        ManufacturerName = string.IsNullOrWhiteSpace(txtManufacturerName.Text) ? null : txtManufacturerName.Text,
                        Model = string.IsNullOrWhiteSpace(txtModel.Text) ? null : txtModel.Text,
                        ClientName = txtClientName.Text,
                        ClientAddress = string.IsNullOrWhiteSpace(txtClientAddress.Text) ? null : txtClientAddress.Text,
                        ClientContact = string.IsNullOrWhiteSpace(txtClientContact.Text) ? null : txtClientContact.Text,
                        WarrantyEndDate = dtpWarrantyEndDate.Value,
                        Ppm = PpmHelper.GetPPMValueFromComboBox(cmbPPM),
                        FileInstallationReports = ReadFileToByteArray(installationReportPath),
                        FilePpmreports = ReadFileToByteArray(ppmReportPath),
                        FileServiceReports = ReadFileToByteArray(serviceReportPath),
                        CreatedAt = DateTime.UtcNow,
                        UserId = currentUserId // Use the stored user ID
                    };

                    dbContext.Reports.Add(newReport);
                }

                dbContext.SaveChanges();
                MessageBox.Show(isEditMode ? "Report updated successfully!" : "Report saved successfully!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving report: {ex.Message}");
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void AddDataForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            dbContext?.Dispose();
        }
    }

}

