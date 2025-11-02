using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReportsManagement.Data;
using ReportsManagement.ExternalServicesAPI_s;
using ReportsManagement.Models;
using System.Drawing.Printing;

namespace ReportsManagement.Forms
{
    public partial class MainDashboardForm : Form
    {
        private PrintDocument printDocument;
        private int currentRowIndex = 0;
        private RepoDbContext dbContext;
        private int? SelectedPPMFilterYear = null;
        private int? SelectedPPMFilterMonth = null;

        public MainDashboardForm()
        {
            InitializeComponent();
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;
            //MessageBox.Show($"Dashboard Loaded - UserId: {UserSession.CurrentUserId}, Username: {UserSession.CurrentUsername}, IsLoggedIn: {UserSession.IsLoggedIn}");
            dbContext = new RepoDbContext();
            InitializeSearchControls();
            SetupPrinting();
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                if (!UserSession.IsLoggedIn)
                {
                    MessageBox.Show("User not logged in");
                    this.Close();
                    return;
                }

                // Only load reports for the current user
                var reports = dbContext.Reports
                    .Where(r => r.UserId == UserSession.CurrentUserId)
                    .ToList();

                var reportsWithStatus = reports.Select(r => new
                {
                    r.Id,
                    r.InstallationDate,
                    r.DeviceEquipmentName,
                    r.ManufacturerSno,
                    r.ManufacturerName,
                    r.Model,
                    r.ClientName,
                    r.ClientAddress,
                    r.ClientContact,
                    r.FileInstallationReports,
                    r.FilePpmreports,
                    r.FileServiceReports,
                    WarrantyEndDate = r.WarrantyEndDate.ToString("dd-MMM-yyyy"),
                    PPM = PpmHelper.FormatPPMDatesForDisplay(r.InstallationDate, r.WarrantyEndDate, r.Ppm),
                    PPMFrequency = PpmHelper.GetPPMDisplayText(r.Ppm),
                    r.CreatedAt,
                    Status = CalculateWarrantyStatus(r.InstallationDate, r.WarrantyEndDate),
                    IsPPMDueThisMonth = PpmHelper.IsPPMDueThisMonth(r.InstallationDate, r.WarrantyEndDate, r.Ppm),
                    IsPPMOverdue = PpmHelper.IsPPMOverdue(r.InstallationDate, r.WarrantyEndDate, r.Ppm),
                    NextPPMDueDate = PpmHelper.GetNextPPMDueDate(r.InstallationDate, r.WarrantyEndDate, r.Ppm)
                }).ToList();

                dgvReports.DataSource = reportsWithStatus;
                FormatDataGridView();

                // Update form title to show current user
                this.Text = $"Reports Dashboard - Welcome {UserSession.CurrentUsername}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reports: {ex.Message}");
            }
        }
        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("User not logged in. Please log in again.");
                this.Close();
                return;
            }

            LoadReports();
        }
        private string CalculateWarrantyStatus(DateTime installationDate, DateTime? warrantyEndDate)
        {
            try
            {
                // Check if warranty date is set
                if (!warrantyEndDate.HasValue)
                    return "Warranty Not Set";

                // Compare with current date
                if (DateTime.Now <= warrantyEndDate.Value)
                {
                    // Calculate days remaining
                    var daysRemaining = (warrantyEndDate.Value - DateTime.Now).Days;

                    if (daysRemaining <= 30)
                        return $"Expiring Soon ({daysRemaining} days)";
                    else if (daysRemaining <= 90)
                        return $"In-Warranty ({daysRemaining} days left)";
                    else
                        return "In-Warranty";
                }
                else
                {
                    var daysExpired = (DateTime.Now - warrantyEndDate.Value).Days;
                    return $"Out of Warranty ({daysExpired} days ago)";
                }
            }
            catch (Exception)
            {
                return "Error Calculating";
            }
        }
        private void FormatDataGridView()
        {
            if (dgvReports.Columns.Count > 0)
            {
                // Remove the event handler first to prevent multiple attachments
                dgvReports.CellFormatting -= DgvReports_CellFormatting;
                dgvReports.CellContentClick -= DgvReports_CellContentClick;
                dgvReports.CellPainting -= dgvReports_CellPainting;
                dgvReports.RowPrePaint -= DgvReports_RowPrePaint;

                // Hide columns that don't need to be displayed
                var columnsToHide = new[] {
                    "FileInstallationReports",
                    "FilePpmreports",
                    "FileServiceReports",
                    "PPMFrequency",
                    "IsPPMDueThisMonth",
                    "IsPPMOverdue",
                    "NextPPMDueDate"
                };

                foreach (var columnName in columnsToHide)
                {
                    if (dgvReports.Columns.Contains(columnName))
                        dgvReports.Columns[columnName].Visible = false;
                }

                //Hide Abstract Columns
                if (dgvReports.Columns["Id"] != null)
                    dgvReports.Columns["Id"].Visible = false;

                if (dgvReports.Columns["CreatedAt"] != null)
                    dgvReports.Columns["CreatedAt"].Visible = false;


                // Format column headers for better readability
                if (dgvReports.Columns.Contains("Id"))
                    dgvReports.Columns["Id"].HeaderText = "ID";

                if (dgvReports.Columns.Contains("InstallationDate"))
                {
                    dgvReports.Columns["InstallationDate"].HeaderText = "Installation Date";
                    dgvReports.Columns["InstallationDate"].DefaultCellStyle.Format = "dd-MMM-yyyy";
                }

                if (dgvReports.Columns.Contains("DeviceEquipmentName"))
                    dgvReports.Columns["DeviceEquipmentName"].HeaderText = "Equipment Name";

                if (dgvReports.Columns.Contains("ManufacturerSno"))
                    dgvReports.Columns["ManufacturerSno"].HeaderText = "Manufacturer S/N";

                if (dgvReports.Columns.Contains("ManufacturerName"))
                    dgvReports.Columns["ManufacturerName"].HeaderText = "Manufacturer";

                if (dgvReports.Columns.Contains("Model"))
                    dgvReports.Columns["Model"].HeaderText = "Model";

                if (dgvReports.Columns.Contains("ClientName"))
                    dgvReports.Columns["ClientName"].HeaderText = "Client Name";

                if (dgvReports.Columns.Contains("ClientAddress"))
                    dgvReports.Columns["ClientAddress"].HeaderText = "Client Address";

                if (dgvReports.Columns.Contains("ClientContact"))
                    dgvReports.Columns["ClientContact"].HeaderText = "Client Contact";

                if (dgvReports.Columns.Contains("WarrantyEndDate"))
                    dgvReports.Columns["WarrantyEndDate"].HeaderText = "Warranty End Date";

                if (dgvReports.Columns.Contains("PPM"))
                    dgvReports.Columns["PPM"].HeaderText = "PPM Schedule";

                if (dgvReports.Columns.Contains("CreatedAt"))
                {
                    dgvReports.Columns["CreatedAt"].HeaderText = "Created Date";
                    dgvReports.Columns["CreatedAt"].DefaultCellStyle.Format = "dd-MMM-yyyy";

                }

                // Format Status column with colors
                if (dgvReports.Columns.Contains("Status"))
                {
                    dgvReports.Columns["Status"].HeaderText = "Warranty Status";
                    dgvReports.CellFormatting += DgvReports_CellFormatting;
                }

                if (!dgvReports.Columns.Contains("ViewInstallation"))
                {
                    var btn = new DataGridViewButtonColumn();
                    btn.Name = "ViewInstallation";
                    btn.HeaderText = "Installation Report";
                    btn.Text = "View";
                    btn.UseColumnTextForButtonValue = true; // Keep this as true
                    btn.Width = 120;
                    dgvReports.Columns.Add(btn);
                }

                if (!dgvReports.Columns.Contains("ViewPPM"))
                {
                    var btn = new DataGridViewButtonColumn();
                    btn.Name = "ViewPPM";
                    btn.HeaderText = "PPM Report";
                    btn.Text = "View";
                    btn.UseColumnTextForButtonValue = true; // Keep this as true
                    btn.Width = 120;
                    dgvReports.Columns.Add(btn);
                }

                if (!dgvReports.Columns.Contains("ViewService"))
                {
                    var btn = new DataGridViewButtonColumn();
                    btn.Name = "ViewService";
                    btn.HeaderText = "Service Report";
                    btn.Text = "View";
                    btn.UseColumnTextForButtonValue = true; // Keep this as true
                    btn.Width = 120;
                    dgvReports.Columns.Add(btn);
                }

                if (!dgvReports.Columns.Contains("Edit"))
                {
                    DataGridViewButtonColumn editButtonColumn = new DataGridViewButtonColumn();
                    editButtonColumn.Name = "Edit";
                    editButtonColumn.HeaderText = "";
                    editButtonColumn.Text = "Edit";
                    editButtonColumn.UseColumnTextForButtonValue = true;
                    editButtonColumn.Width = 70;
                    dgvReports.Columns.Add(editButtonColumn);
                }

                if (!dgvReports.Columns.Contains("Delete"))
                {
                    DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
                    deleteButtonColumn.Name = "Delete";
                    deleteButtonColumn.HeaderText = "";
                    deleteButtonColumn.Text = "Delete";
                    deleteButtonColumn.UseColumnTextForButtonValue = true;
                    deleteButtonColumn.Width = 70;
                    dgvReports.Columns.Add(deleteButtonColumn);
                }

                dgvReports.CellFormatting += DgvReports_CellFormatting;
                dgvReports.CellContentClick += DgvReports_CellContentClick;
                dgvReports.CellPainting += dgvReports_CellPainting;
                dgvReports.RowPrePaint += DgvReports_RowPrePaint;

                // Set AutoSizeColumnsMode to Fill to use all available space
                dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvReports.RowTemplate.Height = 100;

                // Improve overall appearance   
                dgvReports.BorderStyle = BorderStyle.None;
                dgvReports.EnableHeadersVisualStyles = false;
                dgvReports.ColumnHeadersDefaultCellStyle.BackColor = Color.LightBlue;
                dgvReports.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dgvReports.DefaultCellStyle.SelectionBackColor = dgvReports.DefaultCellStyle.BackColor;
                dgvReports.DefaultCellStyle.SelectionForeColor = dgvReports.DefaultCellStyle.ForeColor;
                dgvReports.ColumnHeadersDefaultCellStyle.Font = new Font(dgvReports.Font, FontStyle.Bold);
                dgvReports.ColumnHeadersHeight = 40;

                // Make alternating row colors for better readability
                dgvReports.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

                // Set selection mode
                dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvReports.MultiSelect = false;

                // SET THE COLUMN ORDER - Put file columns together, then Edit and Delete at the end
                int displayIndex = 0;

                // First, show all your data columns in their natural order
                // Then group the file report columns together
                if (dgvReports.Columns.Contains("ViewInstallation"))
                    dgvReports.Columns["ViewInstallation"].DisplayIndex = dgvReports.Columns.Count - 5;

                if (dgvReports.Columns.Contains("ViewPPM"))
                    dgvReports.Columns["ViewPPM"].DisplayIndex = dgvReports.Columns.Count - 4;

                if (dgvReports.Columns.Contains("ViewService"))
                    dgvReports.Columns["ViewService"].DisplayIndex = dgvReports.Columns.Count - 3;

                if (dgvReports.Columns.Contains("Edit"))
                    dgvReports.Columns["Edit"].DisplayIndex = dgvReports.Columns.Count - 2;

                if (dgvReports.Columns.Contains("Delete"))
                    dgvReports.Columns["Delete"].DisplayIndex = dgvReports.Columns.Count - 1;

                // Enable word wrap for PPM column to handle multiple dates
                if (dgvReports.Columns.Contains("PPM"))
                {
                    dgvReports.Columns["PPM"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }
            }
        }
        private void DgvReports_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Only format Status column if it's not already colored by PPM due status
            if (e.ColumnIndex == dgvReports.Columns["Status"]?.Index && e.RowIndex >= 0)
            {
                var row = dgvReports.Rows[e.RowIndex];
                var isPPMDueThisMonth = GetBoolValueFromRow(row, "IsPPMDueThisMonth");
                var isPPMOverdue = GetBoolValueFromRow(row, "IsPPMOverdue");

                // Don't override Status column formatting if row is already colored for PPM
                if (!isPPMDueThisMonth && !isPPMOverdue)
                {
                    var status = dgvReports.Rows[e.RowIndex].Cells["Status"].Value?.ToString();
                    if (!string.IsNullOrEmpty(status))
                    {
                        if (status.Contains("In-Warranty") && !status.Contains("Expiring"))
                        {
                            e.CellStyle.BackColor = Color.LightGreen;
                            e.CellStyle.ForeColor = Color.DarkGreen;
                        }
                        else if (status.Contains("Expiring Soon"))
                        {
                            e.CellStyle.BackColor = Color.LightYellow;
                            e.CellStyle.ForeColor = Color.OrangeRed;
                        }
                        else if (status.Contains("Out of Warranty"))
                        {
                            e.CellStyle.BackColor = Color.LightCoral;
                            e.CellStyle.ForeColor = Color.DarkRed;
                        }
                        else if (status.Contains("Warranty Not Set"))
                        {
                            e.CellStyle.BackColor = Color.LightGray;
                            e.CellStyle.ForeColor = Color.DarkGray;
                        }
                        else
                        {
                            e.CellStyle.BackColor = Color.White;
                            e.CellStyle.ForeColor = Color.Black;
                        }
                        e.CellStyle.Font = new Font(dgvReports.Font, FontStyle.Bold);
                    }
                }
            }
        }
        //private void DgvReports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex < 0) return; // Header row clicked

        //    var columnName = dgvReports.Columns[e.ColumnIndex].Name;
        //    var reportId = Convert.ToInt32(dgvReports.Rows[e.RowIndex].Cells["Id"].Value);

        //    var report = dbContext.Reports.FirstOrDefault(r => r.Id == reportId);
        //    if (report == null)
        //    {
        //        MessageBox.Show("Report not found in database.");
        //        return;
        //    }

        //    if (columnName == "Edit")
        //    {
        //        EditReport(reportId);
        //    }
        //    else if (columnName == "Delete")
        //    {
        //        DeleteReport(reportId);
        //    }

        //    byte[]? fileData = null;

        //    switch (columnName)
        //    {
        //        case "Installation Report":
        //            fileData = report.FileInstallationReports;
        //            break;
        //        case "PPM Report":
        //            fileData = report.FilePpmreports;
        //            break;
        //        case "Service Report":
        //            fileData = report.FileServiceReports;
        //            break;
        //    }

        //    if (fileData != null)
        //    {
        //        string tempFilePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.pdf");
        //        File.WriteAllBytes(tempFilePath, fileData);
        //        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tempFilePath)
        //        {
        //            UseShellExecute = true // will open with default PDF viewer
        //        });
        //    }
        //    else
        //    {
        //        MessageBox.Show("No report file attached for this record.");
        //    }

        //}

        private void DgvReports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var columnName = dgvReports.Columns[e.ColumnIndex].Name;
            var reportId = Convert.ToInt32(dgvReports.Rows[e.RowIndex].Cells["Id"].Value);

            if (columnName == "Edit")
            {
                EditReport(reportId);
                return;
            }
            else if (columnName == "Delete")
            {
                DeleteReport(reportId);
                return;
            }

            byte[]? fileData = null;
            string reportType = string.Empty;

            // Match the ACTUAL column names - note "ViewInstallation" has a typo
            switch (columnName)
            {
                case "ViewInstallation": // This matches your button column name (with typo)
                    fileData = dgvReports.Rows[e.RowIndex].Cells["FileInstallationReports"].Value as byte[];
                    reportType = "Installation";
                    break;
                case "ViewPPM":
                    fileData = dgvReports.Rows[e.RowIndex].Cells["FilePpmreports"].Value as byte[];
                    reportType = "PPM";
                    break;
                case "ViewService":
                    fileData = dgvReports.Rows[e.RowIndex].Cells["FileServiceReports"].Value as byte[];
                    reportType = "Service";
                    break;
            }

            if (fileData != null && fileData.Length > 0)
            {
                try
                {
                    string fileName = $"{reportType}_Report_{reportId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                    string tempFilePath = Path.Combine(Path.GetTempPath(), fileName);

                    File.WriteAllBytes(tempFilePath, fileData);

                    var psi = new ProcessStartInfo
                    {
                        FileName = tempFilePath,
                        UseShellExecute = true
                    };
                    Process.Start(psi);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening file: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("No report file attached for this record.", "No File",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        //private void dgvReports_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        //{
        //    if (e.RowIndex < 0) return; // ignore header row

        //    // Custom style for Edit button
        //    if (e.ColumnIndex >= 0 && dgvReports.Columns[e.ColumnIndex].Name == "Edit" && e.RowIndex >= 0)
        //    {
        //        e.Paint(e.CellBounds, DataGridViewPaintParts.All);

        //        // Draw custom rectangle button
        //        Rectangle rect = e.CellBounds;
        //        rect.Inflate(-4, -4); // padding inside

        //        using (Brush b = new SolidBrush(Color.DodgerBlue))
        //        {
        //            e.Graphics.FillRectangle(b, rect);
        //        }

        //        TextRenderer.DrawText(
        //            e.Graphics,
        //            "Edit",
        //            new Font("Times New Roman", 9, FontStyle.Bold),
        //            rect,
        //            Color.White,
        //            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
        //        );

        //        e.Handled = true;
        //    }

        //    // Custom style for Delete button
        //    if (e.ColumnIndex >= 0 && dgvReports.Columns[e.ColumnIndex].Name == "Delete" && e.RowIndex >= 0)
        //    {
        //        e.Paint(e.CellBounds, DataGridViewPaintParts.All);

        //        Rectangle rect = e.CellBounds;
        //        rect.Inflate(-4, -4);

        //        using (Brush b = new SolidBrush(Color.Crimson))
        //        {
        //            e.Graphics.FillRectangle(b, rect);
        //        }

        //        TextRenderer.DrawText(
        //            e.Graphics,
        //            "Delete",
        //            new Font("Times New Roman", 9, FontStyle.Bold),
        //            rect,
        //            Color.White,
        //            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
        //        );

        //        e.Handled = true;
        //    }
        //}
        private void dgvReports_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return; // ignore header row
            if (e.ColumnIndex < 0) return; // ignore row header
            if (e.RowIndex >= dgvReports.Rows.Count) return; // safety check
            if (dgvReports.Rows[e.RowIndex].IsNewRow) return; // ignore new row placeholder

            var columnName = dgvReports.Columns[e.ColumnIndex].Name;

            // Handle file button columns - show only if file exists
            if (columnName == "ViewInstallation" || columnName == "ViewPPM" || columnName == "ViewService")
            {
                bool hasFile = false;

                // Check if this row has a file for this button column
                switch (columnName)
                {
                    case "ViewInstallation":
                        hasFile = HasFileInRow(e.RowIndex, "FileInstallationReports");
                        break;
                    case "ViewPPM":
                        hasFile = HasFileInRow(e.RowIndex, "FilePpmreports");
                        break;
                    case "ViewService":
                        hasFile = HasFileInRow(e.RowIndex, "FileServiceReports");
                        break;
                }

                if (!hasFile)
                {
                    // Paint empty cell (no button) for rows without files
                    e.Paint(e.CellBounds, DataGridViewPaintParts.Background);
                    e.Handled = true;
                    return;
                }
                else
                {
                    // Paint the View button with custom style
                    e.Paint(e.CellBounds, DataGridViewPaintParts.Background);
                    Rectangle rect = e.CellBounds;
                    rect.Inflate(-4, -4);
                    using (Brush b = new SolidBrush(Color.Green))
                    {
                        e.Graphics.FillRectangle(b, rect);
                    }
                    TextRenderer.DrawText(
                        e.Graphics,
                        "View",
                        new Font("Times New Roman", 9, FontStyle.Bold),
                        rect,
                        Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                    );
                    e.Handled = true;
                    return;
                }
            }

            // Custom style for Edit button
            if (columnName == "Edit")
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background);
                // Draw custom rectangle button
                Rectangle rect = e.CellBounds;
                rect.Inflate(-4, -4); // padding inside
                using (Brush b = new SolidBrush(Color.DodgerBlue))
                {
                    e.Graphics.FillRectangle(b, rect);
                }
                TextRenderer.DrawText(
                    e.Graphics,
                    "Edit",
                    new Font("Times New Roman", 9, FontStyle.Bold),
                    rect,
                    Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
                e.Handled = true;
            }

            // Custom style for Delete button
            if (columnName == "Delete")
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.Background);
                Rectangle rect = e.CellBounds;
                rect.Inflate(-4, -4);
                using (Brush b = new SolidBrush(Color.Crimson))
                {
                    e.Graphics.FillRectangle(b, rect);
                }
                TextRenderer.DrawText(
                    e.Graphics,
                    "Delete",
                    new Font("Times New Roman", 9, FontStyle.Bold),
                    rect,
                    Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
                e.Handled = true;
            }
        }

        // Helper method to check if a specific row has file data
        private bool HasFileInRow(int rowIndex, string columnName)
        {
            try
            {
                if (rowIndex < 0 || rowIndex >= dgvReports.Rows.Count)
                    return false;

                if (dgvReports.Rows[rowIndex].IsNewRow)
                    return false;

                if (!dgvReports.Columns.Contains(columnName))
                    return false;

                var cellValue = dgvReports.Rows[rowIndex].Cells[columnName].Value;
                if (cellValue != null && cellValue != DBNull.Value)
                {
                    byte[] fileData = cellValue as byte[];
                    return fileData != null && fileData.Length > 0;
                }

                return false;
            }
            catch
            {
                return false; // Return false if any error occurs
            }
        }
        private void DgvReports_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvReports.Rows.Count) return;

            DataGridViewRow row = dgvReports.Rows[e.RowIndex];

            // Check if this row has PPM due data
            if (row.DataBoundItem != null)
            {
                var isPPMDueThisMonth = GetBoolValueFromRow(row, "IsPPMDueThisMonth");
                var isPPMOverdue = GetBoolValueFromRow(row, "IsPPMOverdue");

                if (isPPMOverdue)
                {
                    // Red for overdue PPM (past due in current month)
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    row.DefaultCellStyle.Font = new Font(dgvReports.Font, FontStyle.Bold);
                }
                else if (isPPMDueThisMonth)
                {
                    // Orange/Yellow for PPM due this month (future dates)
                    row.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                    row.DefaultCellStyle.ForeColor = Color.OrangeRed;
                    row.DefaultCellStyle.Font = new Font(dgvReports.Font, FontStyle.Bold);
                }
                else
                {
                    // Reset to default colors
                    row.DefaultCellStyle.BackColor = e.RowIndex % 2 == 0 ?
                        dgvReports.DefaultCellStyle.BackColor :
                        dgvReports.AlternatingRowsDefaultCellStyle.BackColor;
                    row.DefaultCellStyle.ForeColor = dgvReports.DefaultCellStyle.ForeColor;
                    row.DefaultCellStyle.Font = dgvReports.DefaultCellStyle.Font;
                }
            }
        }
        private bool GetBoolValueFromRow(DataGridViewRow row, string propertyName)
        {
            try
            {
                var property = row.DataBoundItem.GetType().GetProperty(propertyName);
                if (property != null && property.PropertyType == typeof(bool))
                {
                    return (bool)property.GetValue(row.DataBoundItem);
                }
            }
            catch
            {
                // If we can't get the value, return false
            }
            return false;
        }

        //Edit/Delete
        private void EditReport(int reportId)
        {
            try
            {
                if (!UserSession.IsLoggedIn)
                {
                    MessageBox.Show("Please log in to edit reports.");
                    return;
                }

                var reportToEdit = dbContext.Reports.FirstOrDefault(r => r.Id == reportId);
                if (reportToEdit != null)
                {
                    // Check ownership
                    if (reportToEdit.UserId != UserSession.CurrentUserId)
                    {
                        MessageBox.Show("You can only edit your own reports.");
                        return;
                    }

                    // Pass both the report and user ID
                    using (AddDataForm editForm = new AddDataForm(reportToEdit, UserSession.CurrentUserId))
                    {
                        DialogResult result = editForm.ShowDialog();
                        if (result == DialogResult.OK)
                        {
                            LoadReports(); // Refresh the list
                            MessageBox.Show("Report updated successfully!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing report: {ex.Message}");
            }
        }
        private void DeleteReport(int reportId)
        {
            try
            {
                var reportToDelete = dbContext.Reports.FirstOrDefault(r => r.Id == reportId);

                if (reportToDelete == null)
                {
                    MessageBox.Show("Report not found.");
                    return;
                }

                // Check if the report belongs to the current user
                if (reportToDelete.UserId != UserSession.CurrentUserId)
                {
                    MessageBox.Show("You can only delete your own reports.");
                    return;
                }

                var result = MessageBox.Show(
                    "Are you sure you want to delete this report? This action cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    dbContext.Reports.Remove(reportToDelete);
                    dbContext.SaveChanges();

                    LoadReports(); // Refresh the list
                    MessageBox.Show("Report deleted successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting report: {ex.Message}");
            }
        }
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvReports.SelectedRows.Count > 0)
            {
                var reportId = Convert.ToInt32(dgvReports.SelectedRows[0].Cells["Id"].Value);
                EditReport(reportId);
            }
            else
            {
                MessageBox.Show("Please select a record to edit.");
            }
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvReports.SelectedRows.Count > 0)
            {
                var reportId = Convert.ToInt32(dgvReports.SelectedRows[0].Cells["Id"].Value);
                DeleteReport(reportId);
            }
            else
            {
                MessageBox.Show("Please select a record to delete.");
            }
        }
        private void btnImportCsv_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Please log in to import data.");
                return;
            }

            using (var importForm = new CsvImportForm(UserSession.CurrentUserId))
            {
                if (importForm.ShowDialog() == DialogResult.OK)
                {
                    LoadReports(); // Refresh the grid
                    MessageBox.Show("Data imported successfully!");
                }
            }
        }
        //

        //Search Methods
        private void InitializeSearchControls()
        {
            cmbSearchType.Items.AddRange(new object[] {
                "Installation Date",
                "Device/Equipment Name",
                "Manufacturer S/N",
                "Manufacturer Name",
                "Model",
                "Client Name",
                "Warranty End Date",
                "PPM Date",
                "Warranty Status"
            });
            cmbSearchType.SelectedIndex = 0;

            cmbSearchType.SelectedIndexChanged += CmbSearchType_SelectedIndexChanged;
            btnSearch.Click += BtnSearch_Click;
            btnClearSearch.Click += BtnClearSearch_Click;

            txtSearch.PlaceholderText = "Search...";

            // Initialize Warranty Status dropdown
            cmbWarrantyStatus = new ComboBox
            {
                Visible = false,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = txtSearch.Width,
                Left = txtSearch.Left,
                Top = txtSearch.Top
            };
            cmbWarrantyStatus.Items.AddRange(new object[]
            {
               "In-Warranty",
               "Expiring Soon",
               "Out of Warranty",
                "Warranty Not Set"
            });

            // Add it to the same parent container as txtSearch (probably a panel or the form)
            txtSearch.Parent.Controls.Add(cmbWarrantyStatus);
        }
        private void CmbSearchType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedType = cmbSearchType.SelectedItem.ToString();

            // Types that use a DateTimePicker
            var dateTypes = new[] { "PPM Date", "Installation Date", "Warranty End Date" };

            if (dateTypes.Contains(selectedType))
            {
                txtSearch.Visible = false;
                dtpSearchDate.Visible = true;
                cmbWarrantyStatus.Visible = false;
                dtpSearchDate.Focus();
            }
            else if (selectedType == "Warranty Status")
            {
                txtSearch.Visible = false;
                dtpSearchDate.Visible = false;
                cmbWarrantyStatus.Visible = true;
                cmbWarrantyStatus.SelectedIndex = 0; // Default to first option
                cmbWarrantyStatus.Focus();
            }
            else
            {
                txtSearch.Visible = true;
                dtpSearchDate.Visible = false;
                cmbWarrantyStatus.Visible = false;
                txtSearch.Focus();
            }
        }
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var allReports = dbContext.Reports.ToList();
                var searchType = cmbSearchType.SelectedItem.ToString();
                SelectedPPMFilterYear = null;
                SelectedPPMFilterMonth = null;

                List<Report> filteredReports;

                switch (searchType)
                {
                    case "Manufacturer S/N":
                        filteredReports = SearchByManufacturerSno(allReports);
                        break;
                    case "Client Name":
                        filteredReports = SearchByClientName(allReports);
                        break;
                    case "PPM Date":
                        filteredReports = SearchByPPMDate(allReports);
                        break;
                    case "Installation Date":
                        filteredReports = SearchByInstallationDate(allReports);
                        break;
                    case "Device/Equipment Name":
                        filteredReports = SearchByDeviceName(allReports);
                        break;
                    case "Manufacturer Name":
                        filteredReports = SearchByManufacturerName(allReports);
                        break;
                    case "Model":
                        filteredReports = SearchByModel(allReports);
                        break;
                    case "Warranty End Date":
                        filteredReports = SearchByWarrantyEndDate(allReports);
                        break;
                    case "Warranty Status":
                        filteredReports = SearchByWarrantyStatus(allReports);
                        break;
                    default:
                        filteredReports = allReports;
                        break;
                }


                DisplayFilteredReports(filteredReports);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching reports: {ex.Message}");
            }
        }
        private void BtnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            dtpSearchDate.Value = DateTime.Now;
            cmbSearchType.SelectedIndex = 0;
            cmbWarrantyStatus.SelectedIndex = -1;
            LoadReports(); // Reload all reports
            lblSearchResults.Text = "Showing all records";
        }
        private List<Report> SearchByManufacturerSno(List<Report> reports)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                return reports;

            var searchTerm = txtSearch.Text.Trim().ToLower();
            return reports.Where(r =>
                !string.IsNullOrEmpty(r.ManufacturerSno) &&
                r.ManufacturerSno.ToLower().Contains(searchTerm)
            ).ToList();
        }
        private List<Report> SearchByClientName(List<Report> reports)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                return reports;

            var searchTerm = txtSearch.Text.Trim().ToLower();
            return reports.Where(r =>
                r.ClientName.ToLower().Contains(searchTerm)
            ).ToList();
        }
        private List<Report> SearchByPPMDate(List<Report> reports)
        {
            var selectedDate = dtpSearchDate.Value;
            SelectedPPMFilterYear = selectedDate.Year;
            SelectedPPMFilterMonth = selectedDate.Month;

            return reports.Where(r =>
                PpmHelper.HasPPMInMonthYear(
                    r.InstallationDate,
                    r.WarrantyEndDate,
                    r.Ppm,
                    SelectedPPMFilterYear.Value,
                    SelectedPPMFilterMonth.Value
                )
            ).ToList();
        }
        private List<Report> SearchByInstallationDate(List<Report> reports)
        {
            var selMonth = dtpSearchDate.Value.Month;
            var selYear = dtpSearchDate.Value.Year;

            return reports
                .Where(r => r.InstallationDate.Month == selMonth && r.InstallationDate.Year == selYear).ToList();
        }
        private List<Report> SearchByDeviceName(List<Report> reports)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                return reports;

            var term = txtSearch.Text.Trim().ToLower();
            return reports.Where(r => r.DeviceEquipmentName != null &&
                                      r.DeviceEquipmentName.ToLower().Contains(term)).ToList();
        }
        private List<Report> SearchByManufacturerName(List<Report> reports)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                return reports;

            var term = txtSearch.Text.Trim().ToLower();
            return reports.Where(r => r.ManufacturerName != null &&
                                      r.ManufacturerName.ToLower().Contains(term)).ToList();
        }
        private List<Report> SearchByModel(List<Report> reports)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                return reports;

            var term = txtSearch.Text.Trim().ToLower();
            return reports.Where(r => r.Model != null &&
                                      r.Model.ToLower().Contains(term)).ToList();
        }
        private List<Report> SearchByWarrantyEndDate(List<Report> reports)
        {
            var selMonth = dtpSearchDate.Value.Month;
            var selYear = dtpSearchDate.Value.Year;

            return reports
                .Where(r => r.WarrantyEndDate.Month == selMonth && r.WarrantyEndDate.Year == selYear).ToList();
        }
        private List<Report> SearchByWarrantyStatus(List<Report> reports)
        {
            if (cmbWarrantyStatus.SelectedItem == null)
                return reports;

            var selectedStatus = cmbWarrantyStatus.SelectedItem.ToString().ToLower();

            return reports.Where(r =>
            {
                var status = CalculateWarrantyStatus(r.InstallationDate, r.WarrantyEndDate).ToLower();

                return (selectedStatus.Contains("in-warranty") && status.Contains("in-warranty")) ||
                       (selectedStatus.Contains("expiring") && status.Contains("expiring")) ||
                       (selectedStatus.Contains("out") && status.Contains("out of warranty")) ||
                       (selectedStatus.Contains("not") && status.Contains("warranty not set"));
            }).ToList();
        }
        private void DisplayFilteredReports(List<Report> reports)
        {
            var reportsWithStatus = reports.Select(r => new
            {
                r.Id,
                r.InstallationDate,
                r.DeviceEquipmentName,
                r.ManufacturerSno,
                r.ManufacturerName,
                r.Model,
                r.ClientName,
                r.ClientAddress,
                r.ClientContact,
                //r.WarrantyDuration,
                r.FileInstallationReports,
                r.FilePpmreports,
                r.FileServiceReports,
                WarrantyEndDate = r.WarrantyEndDate.ToString("dd-MMM-yyyy"),
                //PPM = PpmHelper.FormatPPMDatesForDisplay(r.InstallationDate, r.WarrantyEndDate, r.Ppm),
                PPM = PpmHelper.FormatPPMDatesForDisplay(r.InstallationDate, r.WarrantyEndDate, r.Ppm, SelectedPPMFilterYear, SelectedPPMFilterMonth),
                PPMFrequency = PpmHelper.GetPPMDisplayText(r.Ppm),
                //r.CreatedAt,
                Status = CalculateWarrantyStatus(r.InstallationDate, r.WarrantyEndDate)
            }).ToList();

            dgvReports.DataSource = reportsWithStatus;
            FormatDataGridView();

            // Show search results count
            if (reports.Count != dbContext.Reports.Count())
            {
                lblSearchResults.Text = $"Found {reports.Count} record(s)";
            }
            else
            {
                lblSearchResults.Text = "Showing all records";
            }
        }
        //

        //Button Click Methods
        private void btnAddNew_Click(object sender, EventArgs e)
        {

            //MessageBox.Show($"Add Clicked - UserId: {UserSession.CurrentUserId}, IsLoggedIn: {UserSession.IsLoggedIn}");
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Please log in to add reports.");
                return;
            }

            // Pass the current user ID to AddDataForm
            using (AddDataForm addForm = new AddDataForm(UserSession.CurrentUserId))
            {
                DialogResult result = addForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadReports(); // Refresh the DataGridView
                    MessageBox.Show("New report added successfully!");
                }
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReports();
        }
        private void btnPrintPreview_Click(object sender, EventArgs e)
        {
            // Reset the row index
            currentRowIndex = 0;

            // Create a new PrintDocument instance
            printDocument = new PrintDocument();
            SetupPrinting(); // Attach event handlers

            // Create print preview
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument;
            preview.ShowDialog();
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Reset the row index
            currentRowIndex = 0;

            // Create a new PrintDocument instance
            printDocument = new PrintDocument();
            SetupPrinting(); // Attach event handlers

            // Show print dialog
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDocument;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.Logout();
            this.Close();
        }
        //

        //
        //Print Methods
        //private void SetupPrinting()
        //{
        //    printDocument.BeginPrint += PrintDocument_BeginPrint;
        //    printDocument.PrintPage += PrintDocument_PrintPage;

        //    // ✅ Force landscape mode
        //    printDocument.DefaultPageSettings.Landscape = true;
        //}
        //private void PrintDocument_BeginPrint(object sender, PrintEventArgs e)
        //{
        //    currentRowIndex = 0;
        //}
        //private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        //{
        //    int leftMargin = e.MarginBounds.Left;
        //    int topMargin = e.MarginBounds.Top;
        //    int rowHeight = 40;
        //    int columnWidth = 170;
        //    int yPosition = topMargin;
        //    Font headerFont = new Font("Segoe UI", 9, FontStyle.Bold);
        //    Font cellFont = new Font("Segoe UI", 9);
        //    e.Graphics.DrawString("PPM Report Summary", new Font("Segoe UI", 12, FontStyle.Bold),
        //             Brushes.Black, leftMargin, topMargin - 40);

        //    string[] columnsToPrint = { "InstallationDate", "ManufacturerSno", "Model", "ClientName", "PPM" };

        //    // Draw Columns
        //    int xPosition = leftMargin;
        //    foreach (DataGridViewColumn col in dgvReports.Columns)
        //    {
        //        if (columnsToPrint.Contains(col.Name))
        //        {
        //            e.Graphics.DrawRectangle(Pens.Black, xPosition, yPosition, columnWidth, rowHeight);
        //            e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, xPosition + 5, yPosition + 5);
        //            xPosition += columnWidth;
        //        }
        //    }

        //    yPosition += rowHeight;

        //    // Draw rows
        //    while (currentRowIndex < dgvReports.Rows.Count)
        //    {
        //        DataGridViewRow row = dgvReports.Rows[currentRowIndex];
        //        xPosition = leftMargin;

        //        foreach (DataGridViewColumn col in dgvReports.Columns)
        //        {
        //            if (columnsToPrint.Contains(col.Name))
        //            {
        //                string value = FormatCellValue(row.Cells[col.Index].Value, col.Name);

        //                e.Graphics.DrawRectangle(Pens.Black, xPosition, yPosition, columnWidth, rowHeight);
        //                e.Graphics.DrawString(value, cellFont, Brushes.Black, xPosition + 5, yPosition + 5);
        //                xPosition += columnWidth;
        //            }
        //        }

        //        yPosition += rowHeight;
        //        currentRowIndex++;

        //        // Page break check
        //        if (yPosition + rowHeight > e.MarginBounds.Bottom)
        //        {
        //            e.HasMorePages = true;
        //            return;
        //        }
        //    }

        //    e.HasMorePages = false;
        //}
        //private string FormatCellValue(object cellValue, string columnName)
        //{
        //    if (cellValue == null) return string.Empty;

        //    if (columnName == "InstallationDate")
        //    {
        //        DateTime dateValue;
        //        if (DateTime.TryParse(cellValue.ToString(), out dateValue))
        //        {
        //            //return dateValue.ToShortDateString(); // Shows date in short format (e.g., "1/15/2024")
        //            // Alternative formats:
        //            // return dateValue.ToString("d"); // Short date pattern
        //            // return dateValue.ToString("MM/dd/yyyy"); // Specific format
        //            return dateValue.ToString("dd/MMMM/yyyy"); // Day first format
        //        }
        //    }

        //    return cellValue.ToString();
        //}
        //

        //Print Methods - Improved
        private void SetupPrinting()
        {
            printDocument.BeginPrint += PrintDocument_BeginPrint;
            printDocument.PrintPage += PrintDocument_PrintPage;
            // ✅ Force landscape mode
            printDocument.DefaultPageSettings.Landscape = true;

            // ✅ Set narrower margins (in hundredths of an inch)
            printDocument.DefaultPageSettings.Margins = new System.Drawing.Printing.Margins(30, 30, 30, 30);
        }
        private void PrintDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            currentRowIndex = 0;
        }
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // ✅ Reduced margins
            int leftMargin = e.MarginBounds.Left;
            int topMargin = e.MarginBounds.Top;
            int bottomMargin = e.MarginBounds.Bottom;

            int rowHeight = 40;
            int yPosition = topMargin;

            Font headerFont = new Font("Segoe UI", 9, FontStyle.Bold);
            Font cellFont = new Font("Segoe UI", 9);

            // ✅ Draw title with proper spacing
            e.Graphics.DrawString("PPM Report Summary", new Font("Segoe UI", 12, FontStyle.Bold),
                     Brushes.Black, leftMargin, topMargin);

            yPosition += 50; // Space after title

            // ✅ Define individual column widths
            Dictionary<string, int> columnWidths = new Dictionary<string, int>
            {
                { "InstallationDate", 120 },
                { "ManufacturerSno", 200 },
                { "Model", 150 },
                { "ClientName", 250 },
                { "PPM", 120 }
            };

            string[] columnsToPrint = { "InstallationDate", "ManufacturerSno", "Model", "ClientName", "PPM" };

            // ✅ Draw column headers only on first page or when starting new page
            if (currentRowIndex == 0 || yPosition == topMargin + 50)
            {
                int xPosition = leftMargin;
                foreach (DataGridViewColumn col in dgvReports.Columns)
                {
                    if (columnsToPrint.Contains(col.Name))
                    {
                        int colWidth = columnWidths[col.Name];
                        e.Graphics.DrawRectangle(Pens.Black, xPosition, yPosition, colWidth, rowHeight);
                        e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, xPosition + 5, yPosition + 5);
                        xPosition += colWidth;
                    }
                }
                yPosition += rowHeight;
            }

            // ✅ Draw rows with proper pagination
            while (currentRowIndex < dgvReports.Rows.Count)
            {
                // ✅ Check if there's enough space for the next row BEFORE drawing
                if (yPosition + rowHeight > bottomMargin)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataGridViewRow row = dgvReports.Rows[currentRowIndex];
                int xPosition = leftMargin;

                foreach (DataGridViewColumn col in dgvReports.Columns)
                {
                    if (columnsToPrint.Contains(col.Name))
                    {
                        int colWidth = columnWidths[col.Name];
                        string value = FormatCellValue(row.Cells[col.Index].Value, col.Name);

                        // ✅ Draw cell rectangle
                        e.Graphics.DrawRectangle(Pens.Black, xPosition, yPosition, colWidth, rowHeight);

                        // ✅ Draw text with word wrapping if needed
                        RectangleF textRect = new RectangleF(xPosition + 5, yPosition + 5, colWidth - 10, rowHeight - 10);
                        StringFormat format = new StringFormat
                        {
                            Alignment = StringAlignment.Near,
                            LineAlignment = StringAlignment.Near,
                            Trimming = StringTrimming.EllipsisCharacter
                        };

                        e.Graphics.DrawString(value, cellFont, Brushes.Black, textRect, format);
                        xPosition += colWidth;
                    }
                }

                yPosition += rowHeight;
                currentRowIndex++;
            }

            e.HasMorePages = false;
        }
        private string FormatCellValue(object cellValue, string columnName)
        {
            if (cellValue == null) return string.Empty;

            if (columnName == "InstallationDate")
            {
                DateTime dateValue;
                if (DateTime.TryParse(cellValue.ToString(), out dateValue))
                {
                    return dateValue.ToString("dd/MM/yyyy"); // Day first format
                }
            }

            return cellValue.ToString();
        }
        //

        //Export To CSV for google calendar
        private void btnExportCalendar_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Please log in to export data.");
                return;
            }

            try
            {
                // Get current data source (could be filtered or all reports)
                var dataSource = dgvReports.DataSource;
                if (dataSource == null)
                {
                    MessageBox.Show("No data to export.");
                    return;
                }

                // Get the actual reports based on current view
                List<Report> reportsToExport = GetCurrentReports();

                if (reportsToExport.Count == 0)
                {
                    MessageBox.Show("No records to export.");
                    return;
                }

                // Ask user if they want to export ALL PPM dates or just filtered ones
                var result = MessageBox.Show(
                    "Do you want to export ALL PPM dates for these devices?\n\n" +
                    "Yes - Export ALL scheduled PPM dates\n" +
                    "No - Export only dates matching current search filter",
                    "Export Options",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Cancel)
                    return;

                bool exportAllDates = (result == DialogResult.Yes);

                // Create save file dialog
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "CSV Files (*.csv)|*.csv";
                    saveDialog.Title = "Export to Google Calendar";
                    saveDialog.FileName = $"PPM_Calendar_Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        int totalEvents = ExportToGoogleCalendarFormat(reportsToExport, saveDialog.FileName, exportAllDates);
                        MessageBox.Show($"Successfully exported {totalEvents} calendar events for {reportsToExport.Count} devices!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}");
            }
        }
        private List<Report> GetCurrentReports()
        {
            // If we have filtered results, get them from the current DataGridView data source
            var dataSource = dgvReports.DataSource;

            if (dataSource is IEnumerable<object> currentData)
            {
                // Extract the original Report objects from the anonymous type used in DisplayFilteredReports
                var reportIds = new List<int>();

                foreach (var item in currentData)
                {
                    var idProperty = item.GetType().GetProperty("Id");
                    if (idProperty != null)
                    {
                        reportIds.Add((int)idProperty.GetValue(item));
                    }
                }

                return dbContext.Reports.Where(r => reportIds.Contains(r.Id)).ToList();
            }

            // Fallback: return all reports
            return dbContext.Reports.ToList();
        }
        private int ExportToGoogleCalendarFormat(List<Report> reports, string filePath, bool exportAllDates = false)
        {
            int totalEvents = 0;

            using (var writer = new StreamWriter(filePath))
            {
                // Google Calendar CSV header
                writer.WriteLine("Subject,Start Date,Start Time,End Date,End Time,All Day Event,Description,Location,Private");

                foreach (var report in reports)
                {
                    // Get ALL PPM dates for this device
                    var ppmDates = PpmHelper.CalculatePPMDates(
                        report.InstallationDate,
                        report.WarrantyEndDate,
                        report.Ppm
                    );

                    // If not exporting all dates, apply the current search filter
                    if (!exportAllDates && SelectedPPMFilterYear.HasValue && SelectedPPMFilterMonth.HasValue)
                    {
                        ppmDates = ppmDates
                            .Where(d => d.Year == SelectedPPMFilterYear.Value && d.Month == SelectedPPMFilterMonth.Value)
                            .ToList();
                    }

                    // Filter out past dates (optional - you can remove this if you want historical PPM dates)
                    ppmDates = ppmDates.Where(d => d >= DateTime.Today).ToList();

                    foreach (var ppmDate in ppmDates)
                    {
                        // Create event details
                        string subject = $"PPM - {report.DeviceEquipmentName}";
                        string description = $"Manufacturer S/N: {report.ManufacturerSno}\n" +
                                           $"Client: {report.ClientName}\n" +
                                           $"Model: {report.Model}\n" +
                                           //$"PPM Frequency: {PpmHelper.GetPPMDisplayText(report.Ppm)}\n" +
                                           $"Installation Date: {report.InstallationDate:dd-MMM-yyyy}\n" +
                                           $"Warranty End: {report.WarrantyEndDate:dd-MMM-yyyy}";

                        string location = report.ClientAddress ?? string.Empty;

                        // Write CSV line in Google Calendar format
                        writer.WriteLine($"\"{subject}\",{ppmDate:yyyy-MM-dd},09:00,{ppmDate:yyyy-MM-dd},10:00,False,\"{description}\",\"{location}\",True");
                        totalEvents++;
                    }
                }
            }

            return totalEvents;
        }
        //

        private void MainDashboardForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            dbContext?.Dispose();

            // If user is closing the form, logout
            if (UserSession.IsLoggedIn)
            {
                UserSession.Logout();
            }
        }
    }
}
