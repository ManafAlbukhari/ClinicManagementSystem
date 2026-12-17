namespace ClinicManagementSystem.Patients
{
    partial class frmShowPatientDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpAppointments = new System.Windows.Forms.TabPage();
            this.dgvPatientAppointments = new System.Windows.Forms.DataGridView();
            this.tpMedicalRecords = new System.Windows.Forms.TabPage();
            this.dgvPatientMedicalRecords = new System.Windows.Forms.DataGridView();
            this.tpPrescriptions = new System.Windows.Forms.TabPage();
            this.dgvPrescriptions = new System.Windows.Forms.DataGridView();
            this.ctrlPersonCard1 = new ClinicManagementSystem.People.ctrlPersonCard();
            this.lblPatientID = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.pictureBox10 = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.tpAppointments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientAppointments)).BeginInit();
            this.tpMedicalRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientMedicalRecords)).BeginInit();
            this.tpPrescriptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(184)))), ((int)(((byte)(166)))));
            this.lblTitle.Location = new System.Drawing.Point(360, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(236, 45);
            this.lblTitle.TabIndex = 121;
            this.lblTitle.Text = "Patient Details";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpAppointments);
            this.tabControl1.Controls.Add(this.tpMedicalRecords);
            this.tabControl1.Controls.Add(this.tpPrescriptions);
            this.tabControl1.Location = new System.Drawing.Point(12, 325);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(932, 229);
            this.tabControl1.TabIndex = 122;
            // 
            // tpAppointments
            // 
            this.tpAppointments.Controls.Add(this.dgvPatientAppointments);
            this.tpAppointments.Location = new System.Drawing.Point(4, 30);
            this.tpAppointments.Name = "tpAppointments";
            this.tpAppointments.Padding = new System.Windows.Forms.Padding(3);
            this.tpAppointments.Size = new System.Drawing.Size(924, 195);
            this.tpAppointments.TabIndex = 0;
            this.tpAppointments.Text = "Appointments";
            this.tpAppointments.UseVisualStyleBackColor = true;
            // 
            // dgvPatientAppointments
            // 
            this.dgvPatientAppointments.AllowUserToAddRows = false;
            this.dgvPatientAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvPatientAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatientAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatientAppointments.Location = new System.Drawing.Point(3, 3);
            this.dgvPatientAppointments.Name = "dgvPatientAppointments";
            this.dgvPatientAppointments.Size = new System.Drawing.Size(918, 189);
            this.dgvPatientAppointments.TabIndex = 0;
            // 
            // tpMedicalRecords
            // 
            this.tpMedicalRecords.Controls.Add(this.dgvPatientMedicalRecords);
            this.tpMedicalRecords.Location = new System.Drawing.Point(4, 30);
            this.tpMedicalRecords.Name = "tpMedicalRecords";
            this.tpMedicalRecords.Padding = new System.Windows.Forms.Padding(3);
            this.tpMedicalRecords.Size = new System.Drawing.Size(924, 195);
            this.tpMedicalRecords.TabIndex = 1;
            this.tpMedicalRecords.Text = "Medical Records";
            this.tpMedicalRecords.UseVisualStyleBackColor = true;
            // 
            // dgvPatientMedicalRecords
            // 
            this.dgvPatientMedicalRecords.AllowUserToAddRows = false;
            this.dgvPatientMedicalRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvPatientMedicalRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatientMedicalRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatientMedicalRecords.Location = new System.Drawing.Point(3, 3);
            this.dgvPatientMedicalRecords.Name = "dgvPatientMedicalRecords";
            this.dgvPatientMedicalRecords.Size = new System.Drawing.Size(918, 189);
            this.dgvPatientMedicalRecords.TabIndex = 1;
            // 
            // tpPrescriptions
            // 
            this.tpPrescriptions.Controls.Add(this.dgvPrescriptions);
            this.tpPrescriptions.Location = new System.Drawing.Point(4, 30);
            this.tpPrescriptions.Name = "tpPrescriptions";
            this.tpPrescriptions.Size = new System.Drawing.Size(924, 195);
            this.tpPrescriptions.TabIndex = 2;
            this.tpPrescriptions.Text = "Prescriptions";
            this.tpPrescriptions.UseVisualStyleBackColor = true;
            // 
            // dgvPrescriptions
            // 
            this.dgvPrescriptions.AllowUserToAddRows = false;
            this.dgvPrescriptions.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrescriptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescriptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPrescriptions.Location = new System.Drawing.Point(0, 0);
            this.dgvPrescriptions.Name = "dgvPrescriptions";
            this.dgvPrescriptions.Size = new System.Drawing.Size(924, 195);
            this.dgvPrescriptions.TabIndex = 2;
            // 
            // ctrlPersonCard1
            // 
            this.ctrlPersonCard1.BackColor = System.Drawing.Color.White;
            this.ctrlPersonCard1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlPersonCard1.Location = new System.Drawing.Point(2, 93);
            this.ctrlPersonCard1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ctrlPersonCard1.Name = "ctrlPersonCard1";
            this.ctrlPersonCard1.Size = new System.Drawing.Size(942, 226);
            this.ctrlPersonCard1.TabIndex = 123;
            // 
            // lblPatientID
            // 
            this.lblPatientID.AutoSize = true;
            this.lblPatientID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientID.Location = new System.Drawing.Point(178, 58);
            this.lblPatientID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPatientID.Name = "lblPatientID";
            this.lblPatientID.Size = new System.Drawing.Size(41, 21);
            this.lblPatientID.TabIndex = 125;
            this.lblPatientID.Text = "N/A";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(29, 58);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(90, 21);
            this.label22.TabIndex = 124;
            this.label22.Text = "PatientID :";
            // 
            // pictureBox10
            // 
            this.pictureBox10.Image = global::ClinicManagementSystem.Properties.Resources.id_card32;
            this.pictureBox10.Location = new System.Drawing.Point(131, 55);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Size = new System.Drawing.Size(31, 26);
            this.pictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox10.TabIndex = 126;
            this.pictureBox10.TabStop = false;
            // 
            // frmShowPatientDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(947, 560);
            this.Controls.Add(this.lblPatientID);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.pictureBox10);
            this.Controls.Add(this.ctrlPersonCard1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmShowPatientDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Show Patient Details";
            this.Load += new System.EventHandler(this.frmShowPatientDetails_Load);
            this.tabControl1.ResumeLayout(false);
            this.tpAppointments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientAppointments)).EndInit();
            this.tpMedicalRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientMedicalRecords)).EndInit();
            this.tpPrescriptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescriptions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpAppointments;
        private System.Windows.Forms.TabPage tpMedicalRecords;
        private System.Windows.Forms.TabPage tpPrescriptions;
        private System.Windows.Forms.DataGridView dgvPatientAppointments;
        private System.Windows.Forms.DataGridView dgvPatientMedicalRecords;
        private System.Windows.Forms.DataGridView dgvPrescriptions;
        private People.ctrlPersonCard ctrlPersonCard1;
        private System.Windows.Forms.Label lblPatientID;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.PictureBox pictureBox10;
    }
}