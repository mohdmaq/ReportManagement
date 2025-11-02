namespace ReportsManagement.Forms
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvReports;
        private Button btnAddNew;
        private Button btnRefresh;
        private Panel panelHeader;
        private Button btnImportCsv;


        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new Panel();
            btnImportCsv = new Button();
            btnPrint = new Button();
            btnLogout = new Button();
            pnlSearch = new Panel();
            lblSearchResults = new Label();
            btnClearSearch = new Button();
            btnSearch = new Button();
            dtpSearchDate = new DateTimePicker();
            txtSearch = new TextBox();
            cmbSearchType = new ComboBox();
            btnRefresh = new Button();
            btnAddNew = new Button();
            dgvReports = new DataGridView();
            btnExportCalendar = new Button();
            panelHeader.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = SystemColors.ControlLight;
            panelHeader.Controls.Add(btnExportCalendar);
            panelHeader.Controls.Add(btnImportCsv);
            panelHeader.Controls.Add(btnPrint);
            panelHeader.Controls.Add(btnLogout);
            panelHeader.Controls.Add(pnlSearch);
            panelHeader.Controls.Add(btnRefresh);
            panelHeader.Controls.Add(btnAddNew);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1004, 104);
            panelHeader.TabIndex = 0;
            // 
            // btnImportCsv
            // 
            btnImportCsv.BackColor = Color.FromArgb(23, 162, 184);
            btnImportCsv.FlatStyle = FlatStyle.Flat;
            btnImportCsv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnImportCsv.ForeColor = Color.White;
            btnImportCsv.Location = new Point(133, 12);
            btnImportCsv.Name = "btnImportCsv";
            btnImportCsv.Size = new Size(120, 30);
            btnImportCsv.TabIndex = 0;
            btnImportCsv.Text = "Import CSV";
            btnImportCsv.UseVisualStyleBackColor = false;
            btnImportCsv.Click += btnImportCsv_Click;
            // 
            // btnPrint
            // 
            btnPrint.Anchor = AnchorStyles.Left;
            btnPrint.BackColor = Color.Black;
            btnPrint.FlatStyle = FlatStyle.Popup;
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(88, 72);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(26, 23);
            btnPrint.TabIndex = 4;
            btnPrint.Text = "🖨️";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Right;
            btnLogout.BackColor = Color.Crimson;
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(922, 12);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // pnlSearch
            // 
            pnlSearch.Anchor = AnchorStyles.Top;
            pnlSearch.BackColor = SystemColors.GradientActiveCaption;
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(lblSearchResults);
            pnlSearch.Controls.Add(btnClearSearch);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(dtpSearchDate);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(cmbSearchType);
            pnlSearch.Location = new Point(161, 12);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(700, 60);
            pnlSearch.TabIndex = 2;
            // 
            // lblSearchResults
            // 
            lblSearchResults.BackColor = SystemColors.Control;
            lblSearchResults.FlatStyle = FlatStyle.Popup;
            lblSearchResults.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearchResults.ForeColor = Color.Blue;
            lblSearchResults.Location = new Point(530, 15);
            lblSearchResults.Name = "lblSearchResults";
            lblSearchResults.Size = new Size(150, 28);
            lblSearchResults.TabIndex = 5;
            lblSearchResults.Text = "Showing All Records";
            lblSearchResults.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClearSearch
            // 
            btnClearSearch.BackColor = Color.FromArgb(255, 128, 128);
            btnClearSearch.FlatAppearance.BorderColor = Color.White;
            btnClearSearch.FlatAppearance.BorderSize = 0;
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClearSearch.ForeColor = Color.White;
            btnClearSearch.Location = new Point(436, 14);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(80, 24);
            btnClearSearch.TabIndex = 4;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(0, 192, 0);
            btnSearch.BackgroundImageLayout = ImageLayout.None;
            btnSearch.FlatAppearance.BorderColor = Color.White;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.ButtonHighlight;
            btnSearch.Location = new Point(350, 15);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 23);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dtpSearchDate
            // 
            dtpSearchDate.CustomFormat = "MMMM yyyy";
            dtpSearchDate.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpSearchDate.Format = DateTimePickerFormat.Custom;
            dtpSearchDate.Location = new Point(140, 15);
            dtpSearchDate.Name = "dtpSearchDate";
            dtpSearchDate.ShowUpDown = true;
            dtpSearchDate.Size = new Size(200, 21);
            dtpSearchDate.TabIndex = 2;
            dtpSearchDate.Visible = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(140, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 1;
            // 
            // cmbSearchType
            // 
            cmbSearchType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchType.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSearchType.FormattingEnabled = true;
            cmbSearchType.Location = new Point(10, 15);
            cmbSearchType.Name = "cmbSearchType";
            cmbSearchType.Size = new Size(120, 23);
            cmbSearchType.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(255, 255, 192);
            btnRefresh.FlatStyle = FlatStyle.Popup;
            btnRefresh.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(7, 68);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 30);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.DodgerBlue;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(7, 12);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(120, 30);
            btnAddNew.TabIndex = 0;
            btnAddNew.Text = "Add New Report";
            btnAddNew.UseVisualStyleBackColor = false;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // dgvReports
            // 
            dgvReports.AllowUserToAddRows = false;
            dgvReports.AllowUserToDeleteRows = false;
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.BackgroundColor = Color.White;
            dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReports.Dock = DockStyle.Fill;
            dgvReports.Location = new Point(0, 104);
            dgvReports.Name = "dgvReports";
            dgvReports.ReadOnly = true;
            dgvReports.Size = new Size(1004, 496);
            dgvReports.TabIndex = 1;
            // 
            // btnExportCalendar
            // 
            btnExportCalendar.BackColor = Color.FromArgb(255, 128, 255);
            btnExportCalendar.FlatStyle = FlatStyle.Flat;
            btnExportCalendar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportCalendar.ForeColor = Color.White;
            btnExportCalendar.Location = new Point(120, 68);
            btnExportCalendar.Name = "btnExportCalendar";
            btnExportCalendar.Size = new Size(120, 30);
            btnExportCalendar.TabIndex = 5;
            btnExportCalendar.Text = "Export CSV";
            btnExportCalendar.UseVisualStyleBackColor = false;
            btnExportCalendar.Click += btnExportCalendar_Click;
            // 
            // MainDashboardForm
            // 
            ClientSize = new Size(1004, 600);
            Controls.Add(dgvReports);
            Controls.Add(panelHeader);
            Name = "MainDashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports Dashboard";
            WindowState = FormWindowState.Maximized;
            FormClosing += MainDashboardForm_FormClosing;
            panelHeader.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSearch;
        private DateTimePicker dtpSearchDate;
        private TextBox txtSearch;
        private ComboBox cmbSearchType;
        private ComboBox cmbWarrantyStatus;
        private Button btnClearSearch;
        private Button btnSearch;
        private Label lblSearchResults;
        private Button btnLogout;
        private Button btnPrint;
        private Button btnExportCalendar;
    }
}