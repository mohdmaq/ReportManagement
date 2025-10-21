namespace ReportsManagement.Forms
{
    partial class AddDataForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        //Controls
        private Label lblInstallationDate;
        private DateTimePicker dtpInstallationDate;

        private Label lblDeviceEquipmentName;
        private TextBox txtDeviceEquipmentName;
        private Label lblManufacturersSno;
        private TextBox txtManufacturersSno;
        private Label lblManufacturerName;
        private TextBox txtManufacturerName;
        private Label lblModel;
        private TextBox txtModel;

        private Label lblClientName;
        private TextBox txtClientName;
        private Label lblClientAddress;
        private TextBox txtClientAddress;
        private Label lblClientContact;
        private TextBox txtClientContact;

        private Label lblWarrantyDuration;
        private DateTimePicker dtpWarrantyEndDate;

        private Label lblPPM;
        private ComboBox cmbPPM;

        private Button btnBrowseInstallationReport;
        private Label lblInstallationReport;
        private Button btnBrowsePPMReport;
        private Label lblPPMReport;
        private Button btnBrowseServiceReport;
        private Label lblServiceReport;

        private Button btnSave;
        private Button btnCancel;

       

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
        private void InitializeComponent()
        {
            lblInstallationDate = new Label();
            dtpInstallationDate = new DateTimePicker();
            lblDeviceEquipmentName = new Label();
            txtDeviceEquipmentName = new TextBox();
            lblManufacturersSno = new Label();
            txtManufacturersSno = new TextBox();
            lblManufacturerName = new Label();
            txtManufacturerName = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblClientName = new Label();
            txtClientName = new TextBox();
            lblClientAddress = new Label();
            txtClientAddress = new TextBox();
            lblClientContact = new Label();
            txtClientContact = new TextBox();
            lblWarrantyDuration = new Label();
            dtpWarrantyEndDate = new DateTimePicker();
            cmbPPM = new ComboBox();
            btnBrowseInstallationReport = new Button();
            lblInstallationReport = new Label();
            btnBrowsePPMReport = new Button();
            lblPPMReport = new Label();
            btnBrowseServiceReport = new Button();
            lblServiceReport = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblInstallationDate
            // 
            lblInstallationDate.AutoSize = true;
            lblInstallationDate.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInstallationDate.Location = new Point(30, 30);
            lblInstallationDate.Name = "lblInstallationDate";
            lblInstallationDate.Size = new Size(100, 15);
            lblInstallationDate.TabIndex = 0;
            lblInstallationDate.Text = "Installation Date:";
            // 
            // dtpInstallationDate
            // 
            dtpInstallationDate.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpInstallationDate.Location = new Point(180, 27);
            dtpInstallationDate.Name = "dtpInstallationDate";
            dtpInstallationDate.Size = new Size(250, 21);
            dtpInstallationDate.TabIndex = 1;
            // 
            // lblDeviceEquipmentName
            // 
            lblDeviceEquipmentName.AutoSize = true;
            lblDeviceEquipmentName.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeviceEquipmentName.Location = new Point(30, 65);
            lblDeviceEquipmentName.Name = "lblDeviceEquipmentName";
            lblDeviceEquipmentName.Size = new Size(140, 15);
            lblDeviceEquipmentName.TabIndex = 2;
            lblDeviceEquipmentName.Text = "Device/Equipment Name:";
            // 
            // txtDeviceEquipmentName
            // 
            txtDeviceEquipmentName.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDeviceEquipmentName.Location = new Point(180, 62);
            txtDeviceEquipmentName.Name = "txtDeviceEquipmentName";
            txtDeviceEquipmentName.Size = new Size(250, 21);
            txtDeviceEquipmentName.TabIndex = 3;
            // 
            // lblManufacturersSno
            // 
            lblManufacturersSno.AutoSize = true;
            lblManufacturersSno.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManufacturersSno.Location = new Point(30, 100);
            lblManufacturersSno.Name = "lblManufacturersSno";
            lblManufacturersSno.Size = new Size(107, 15);
            lblManufacturersSno.TabIndex = 4;
            lblManufacturersSno.Text = "Manufacturer S/N:";
            // 
            // txtManufacturersSno
            // 
            txtManufacturersSno.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtManufacturersSno.Location = new Point(180, 97);
            txtManufacturersSno.Name = "txtManufacturersSno";
            txtManufacturersSno.Size = new Size(250, 21);
            txtManufacturersSno.TabIndex = 5;
            // 
            // lblManufacturerName
            // 
            lblManufacturerName.AutoSize = true;
            lblManufacturerName.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManufacturerName.Location = new Point(30, 135);
            lblManufacturerName.Name = "lblManufacturerName";
            lblManufacturerName.Size = new Size(118, 15);
            lblManufacturerName.TabIndex = 6;
            lblManufacturerName.Text = "Manufacturer Name:";
            // 
            // txtManufacturerName
            // 
            txtManufacturerName.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtManufacturerName.Location = new Point(180, 132);
            txtManufacturerName.Name = "txtManufacturerName";
            txtManufacturerName.Size = new Size(250, 21);
            txtManufacturerName.TabIndex = 7;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblModel.Location = new Point(30, 170);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(44, 15);
            lblModel.TabIndex = 8;
            lblModel.Text = "Model:";
            // 
            // txtModel
            // 
            txtModel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtModel.Location = new Point(180, 167);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(250, 21);
            txtModel.TabIndex = 9;
            // 
            // lblClientName
            // 
            lblClientName.AutoSize = true;
            lblClientName.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClientName.Location = new Point(30, 205);
            lblClientName.Name = "lblClientName";
            lblClientName.Size = new Size(79, 15);
            lblClientName.TabIndex = 10;
            lblClientName.Text = "Client Name:";
            // 
            // txtClientName
            // 
            txtClientName.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientName.Location = new Point(180, 202);
            txtClientName.Name = "txtClientName";
            txtClientName.Size = new Size(250, 21);
            txtClientName.TabIndex = 11;
            // 
            // lblClientAddress
            // 
            lblClientAddress.AutoSize = true;
            lblClientAddress.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClientAddress.Location = new Point(30, 240);
            lblClientAddress.Name = "lblClientAddress";
            lblClientAddress.Size = new Size(88, 15);
            lblClientAddress.TabIndex = 12;
            lblClientAddress.Text = "Client Address:";
            // 
            // txtClientAddress
            // 
            txtClientAddress.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientAddress.Location = new Point(180, 237);
            txtClientAddress.Multiline = true;
            txtClientAddress.Name = "txtClientAddress";
            txtClientAddress.Size = new Size(250, 40);
            txtClientAddress.TabIndex = 13;
            // 
            // lblClientContact
            // 
            lblClientContact.AutoSize = true;
            lblClientContact.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClientContact.Location = new Point(30, 290);
            lblClientContact.Name = "lblClientContact";
            lblClientContact.Size = new Size(89, 15);
            lblClientContact.TabIndex = 14;
            lblClientContact.Text = "Client Contact:";
            // 
            // txtClientContact
            // 
            txtClientContact.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtClientContact.Location = new Point(180, 287);
            txtClientContact.Name = "txtClientContact";
            txtClientContact.Size = new Size(250, 21);
            txtClientContact.TabIndex = 15;
            // 
            // lblWarrantyDuration
            // 
            lblWarrantyDuration.AutoSize = true;
            lblWarrantyDuration.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWarrantyDuration.Location = new Point(30, 325);
            lblWarrantyDuration.Name = "lblWarrantyDuration";
            lblWarrantyDuration.Size = new Size(111, 15);
            lblWarrantyDuration.TabIndex = 16;
            lblWarrantyDuration.Text = "Warranty End Date:";
            // 
            // dtpWarrantyEndDate
            // 
            dtpWarrantyEndDate.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpWarrantyEndDate.Location = new Point(180, 322);
            dtpWarrantyEndDate.Name = "dtpWarrantyEndDate";
            dtpWarrantyEndDate.Size = new Size(250, 21);
            dtpWarrantyEndDate.TabIndex = 17;
            // 
            // cmbPPM
            // 
            cmbPPM.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPPM.FormattingEnabled = true;
            cmbPPM.Location = new Point(180, 360);
            cmbPPM.Name = "cmbPPM";
            cmbPPM.Size = new Size(250, 23);
            cmbPPM.TabIndex = 10;
            // 
            // btnBrowseInstallationReport
            // 
            btnBrowseInstallationReport.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowseInstallationReport.Location = new Point(30, 400);
            btnBrowseInstallationReport.Name = "btnBrowseInstallationReport";
            btnBrowseInstallationReport.Size = new Size(140, 25);
            btnBrowseInstallationReport.TabIndex = 20;
            btnBrowseInstallationReport.Text = "Installation Report";
            btnBrowseInstallationReport.UseVisualStyleBackColor = true;
            btnBrowseInstallationReport.Click += btnBrowseInstallationReport_Click;
            // 
            // lblInstallationReport
            // 
            lblInstallationReport.AutoSize = true;
            lblInstallationReport.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstallationReport.Location = new Point(180, 405);
            lblInstallationReport.Name = "lblInstallationReport";
            lblInstallationReport.Size = new Size(81, 15);
            lblInstallationReport.TabIndex = 21;
            lblInstallationReport.Text = "No file selected";
            // 
            // btnBrowsePPMReport
            // 
            btnBrowsePPMReport.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowsePPMReport.Location = new Point(30, 435);
            btnBrowsePPMReport.Name = "btnBrowsePPMReport";
            btnBrowsePPMReport.Size = new Size(140, 25);
            btnBrowsePPMReport.TabIndex = 22;
            btnBrowsePPMReport.Text = "PPM Report";
            btnBrowsePPMReport.UseVisualStyleBackColor = true;
            btnBrowsePPMReport.Click += btnBrowsePPMReport_Click;
            // 
            // lblPPMReport
            // 
            lblPPMReport.AutoSize = true;
            lblPPMReport.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPPMReport.Location = new Point(180, 440);
            lblPPMReport.Name = "lblPPMReport";
            lblPPMReport.Size = new Size(81, 15);
            lblPPMReport.TabIndex = 23;
            lblPPMReport.Text = "No file selected";
            // 
            // btnBrowseServiceReport
            // 
            btnBrowseServiceReport.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowseServiceReport.Location = new Point(30, 470);
            btnBrowseServiceReport.Name = "btnBrowseServiceReport";
            btnBrowseServiceReport.Size = new Size(140, 25);
            btnBrowseServiceReport.TabIndex = 24;
            btnBrowseServiceReport.Text = "Service Report";
            btnBrowseServiceReport.UseVisualStyleBackColor = true;
            btnBrowseServiceReport.Click += btnBrowseServiceReport_Click;
            // 
            // lblServiceReport
            // 
            lblServiceReport.AutoSize = true;
            lblServiceReport.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblServiceReport.Location = new Point(180, 475);
            lblServiceReport.Name = "lblServiceReport";
            lblServiceReport.Size = new Size(81, 15);
            lblServiceReport.TabIndex = 25;
            lblServiceReport.Text = "No file selected";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(76, 175, 80);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(270, 510);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 30);
            btnSave.TabIndex = 26;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(355, 510);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 30);
            btnCancel.TabIndex = 27;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(30, 360);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 28;
            label1.Text = "PPM:";
            // 
            // AddDataForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 560);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblServiceReport);
            Controls.Add(btnBrowseServiceReport);
            Controls.Add(lblPPMReport);
            Controls.Add(btnBrowsePPMReport);
            Controls.Add(lblInstallationReport);
            Controls.Add(btnBrowseInstallationReport);
            Controls.Add(dtpWarrantyEndDate);
            Controls.Add(lblWarrantyDuration);
            Controls.Add(txtClientContact);
            Controls.Add(lblClientContact);
            Controls.Add(txtClientAddress);
            Controls.Add(lblClientAddress);
            Controls.Add(txtClientName);
            Controls.Add(lblClientName);
            Controls.Add(txtModel);
            Controls.Add(lblModel);
            Controls.Add(cmbPPM);
            Controls.Add(txtManufacturerName);
            Controls.Add(lblManufacturerName);
            Controls.Add(txtManufacturersSno);
            Controls.Add(lblManufacturersSno);
            Controls.Add(txtDeviceEquipmentName);
            Controls.Add(lblDeviceEquipmentName);
            Controls.Add(dtpInstallationDate);
            Controls.Add(lblInstallationDate);
            Font = new Font("Segoe UI", 9F);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddDataForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Report";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
    }
}