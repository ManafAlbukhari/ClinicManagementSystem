using BusinessLayer;
using ClinicManagementSystem.Appointments.Medical_Records;
using ClinicManagementSystem.Payments;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagementSystem.Appointments
{
    public partial class frmListAppointments : Form
    {
        private DataTable _dtAllAppointments;

        public frmListAppointments()
        {
            InitializeComponent();
        }

        private void _RefreshAppointmentsList()
        {
            clsAppointment.UpdateNoShowAppointments();

            _dtAllAppointments = clsAppointment.GetAllAppointments();
            dgvAllAppointments.DataSource = _dtAllAppointments;

            dgvAllAppointments.Font = new Font(dgvAllAppointments.Font.FontFamily, 10);

            lblRecords.Text = dgvAllAppointments.Rows.Count.ToString();

        }

        private void frmListAppointments_Load(object sender, EventArgs e)
        {
            clsAppointment.UpdateNoShowAppointments();

            _dtAllAppointments = clsAppointment.GetAllAppointments();

            dgvAllAppointments.DataSource = _dtAllAppointments;

            dgvAllAppointments.Font = new Font(dgvAllAppointments.Font.FontFamily, 10);

            lblRecords.Text = dgvAllAppointments.Rows.Count.ToString();

            cbFilter.SelectedIndex = 0;

            if(dgvAllAppointments.Rows.Count > 0 )
            {
                dgvAllAppointments.Columns["AppointmentID"].HeaderText = "Appointment ID";
                dgvAllAppointments.Columns["AppointmentID"].Width = 100;

                dgvAllAppointments.Columns["PatientID"].HeaderText = "Patient ID";
                dgvAllAppointments.Columns["PatientID"].Width = 90;

                dgvAllAppointments.Columns["DoctorID"].HeaderText = "Doctor ID";
                dgvAllAppointments.Columns["DoctorID"].Width = 90;

                dgvAllAppointments.Columns["MedicalRecordID"].HeaderText = "Medical Record ID";
                dgvAllAppointments.Columns["MedicalRecordID"].Width = 120;

                dgvAllAppointments.Columns["PaymentID"].HeaderText = "Payment ID";
                dgvAllAppointments.Columns["PaymentID"].Width = 100;

                dgvAllAppointments.Columns["PatientFullName"].HeaderText = "Patient FullName";
                dgvAllAppointments.Columns["PatientFullName"].Width = 250;

                dgvAllAppointments.Columns["DoctorFullName"].HeaderText = "Doctor FullName";
                dgvAllAppointments.Columns["DoctorFullName"].Width = 250;

                dgvAllAppointments.Columns["AppointmentDateTime"].HeaderText = "Appointment Date & Time";
                dgvAllAppointments.Columns["AppointmentDateTime"].Width = 150;

                dgvAllAppointments.Columns["AppointmentStatus"].HeaderText = "Appointment Status";
                dgvAllAppointments.Columns["AppointmentStatus"].Width = 100;
            }

        }

        private string _GetColumnNameFromComboBox()
        {
            switch (cbFilter.Text)
            {
                case "Appointment ID":
                    return "AppointmentID";

                case "Patient ID":
                    return "PatientID";

                case "Doctor ID":
                    return "DoctorID";

                case "Patient Name":
                    return "PatientFullName";

                case "Doctor Name":
                    return "DoctorFullName";

                case "Status":
                    return "AppointmentStatus";

                default:
                    return "None";
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilter.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllAppointments == null)
                return;

            string FilterValueText = txtFilterValue.Text.Trim();
            string ColumnName = _GetColumnNameFromComboBox();

            if (string.IsNullOrWhiteSpace(FilterValueText))
            {
                _dtAllAppointments.DefaultView.RowFilter = "";
                lblRecords.Text = dgvAllAppointments.Rows.Count.ToString();
                return;
            }

            if (ColumnName == "AppointmentID" || ColumnName == "PatientID" || ColumnName == "DoctorID")
            {
                if (int.TryParse(FilterValueText, out int Number))
                    _dtAllAppointments.DefaultView.RowFilter = $"[{ColumnName}] = {FilterValueText}";
                else
                {
                    txtFilterValue.Text = "";
                    txtFilterValue.Focus();
                }
            }

            else
                _dtAllAppointments.DefaultView.RowFilter = $"[{ColumnName}] LIKE '%{FilterValueText}%'";

            lblRecords.Text = dgvAllAppointments.Rows.Count.ToString();
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            frmAddUpdateAppointment frm = new frmAddUpdateAppointment();
            frm.ShowDialog();

            _RefreshAppointmentsList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void makePaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

            frmAddPayment frm = new frmAddPayment(AppointmentID);
            frm.ShowDialog();

            _RefreshAppointmentsList();

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            int AppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

            clsAppointment Appointment = clsAppointment.FindByAppointmentID(AppointmentID);


            // To make a payment: The appointment should be not paid yet and not Cancelled and not Completed
            makePaymentToolStripMenuItem.Enabled = !Appointment.IsPaymentExist() && !Appointment.IsAppointmentConfirmed() && !Appointment.IsAppointmentCancelled();

            // To Cancel appointment: The appointment should be not paid yet and not Cancelled
            CancelAppointmentToolStripMenuItem.Enabled = !Appointment.IsPaymentExist() && !Appointment.IsAppointmentCancelled();

            editAppointmentToolStripMenuItem.Enabled = !Appointment.IsAppointmentCancelled() && !Appointment.IsAppointmentCompleted();

            AttendAppointmenttoolStripMenuItem.Enabled = Appointment.IsPaymentExist() && Appointment.IsAppointmentConfirmed();


            AddMedicalRecordtoolStripMenuItem.Enabled = !Appointment.DoesAppointmentHaveMedical() && Appointment.IsAppointmentCompleted();

        }

        private void CancelAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

            clsAppointment Appointment = clsAppointment.FindByAppointmentID(AppointmentID);

            if(MessageBox.Show("Do You Want To Cancel this Appointment ID: " + AppointmentID.ToString(), "Cancel", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if(!Appointment.IsPaymentExist())
                {
                    if(Appointment.Cancel())
                    {
                        MessageBox.Show("Appointment Was Cancelled Successfully With ID : " + AppointmentID.ToString(), "Cancelled",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Appointment Faild To Cancel", "Faild",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Error: You Cannot Cancel Appointment After Payment : ", "Error",
                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            _RefreshAppointmentsList();
        }

        private void addNewAppointmentToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddUpdateAppointment frm = new frmAddUpdateAppointment();
            frm.ShowDialog();

            _RefreshAppointmentsList();
        }

        private void editAppointmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

            frmAddUpdateAppointment frm = new frmAddUpdateAppointment(AppointmentID);
            frm.ShowDialog();

            _RefreshAppointmentsList();
        }

        private void AttendAppointmenttoolStripMenuItem2_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

            clsAppointment Appointment = clsAppointment.FindByAppointmentID(AppointmentID);

            string Patient = (string)dgvAllAppointments.CurrentRow.Cells[5].Value;
            string Doctor = (string)dgvAllAppointments.CurrentRow.Cells[6].Value;

            if (MessageBox.Show($"Attend Appointment? \n\nPatient: {Patient} \n\nDoctor: Dr. {Doctor} ", "Appointment", MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if(Appointment.Complete())
                    MessageBox.Show("Appointment Completed Successfully.", "Done", MessageBoxButtons.OK, 
                        MessageBoxIcon.Information);
                
                else
                    MessageBox.Show("Cannot complete an appointment before its scheduled time.", "Faild", MessageBoxButtons.OK, 
                        MessageBoxIcon.Error);
            }

            _RefreshAppointmentsList();
        }

        private void AddMedicalRecordtoolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvAllAppointments.CurrentRow.Cells[0].Value;

            frmAddMedicalRecord frm = new frmAddMedicalRecord(AppointmentID);
            frm.ShowDialog();


            _RefreshAppointmentsList();
        }
    }
}
