using BusinessLayer;
using ClinicManagementSystem.Appointments.Prescriptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagementSystem.Appointments.Medical_Records
{
    public partial class frmAddMedicalRecord : Form
    {
        private clsMedicalRecord _MedicalRecord;

        private int _AppointmentID = -1;
        private clsAppointment _Appointment;
        public frmAddMedicalRecord(int AppointmentID)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
        }

        private void _ResetDefaultValues()
        {
            _MedicalRecord = new clsMedicalRecord();
            this.Text = "Add Medical Record";

            txtVisitDescription.Text = "";
            txtDiagnosis.Text = "";
            txtNotes.Text = "";

            btnAddPrescription.Enabled = false;
        }

        private void frmAddMedicalRecord_Load(object sender, EventArgs e)
        {
            ctrlAppointmentCard1.LoadAppointmenInfo(_AppointmentID);

            _ResetDefaultValues();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _MedicalRecord.VisitDescription = txtVisitDescription.Text.Trim();
            _MedicalRecord.Diagnosis = txtDiagnosis.Text.Trim();
            _MedicalRecord.AdditionalNotes = txtNotes.Text.Trim();

            if(_MedicalRecord.Save())
            {
                lblMedicalRecordID.Text = _MedicalRecord.MedicalRecordID.ToString();

                ctrlAppointmentCard1.SelectedAppointmentInfo.MedicalRecordID = _MedicalRecord.MedicalRecordID;

                if(ctrlAppointmentCard1.SelectedAppointmentInfo.Save())
                {
                    MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


            btnAddPrescription.Enabled = true;
            btnSave.Enabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddPrescription_Click(object sender, EventArgs e)
        {

            frmAddPrescription frm = new frmAddPrescription(ctrlAppointmentCard1.SelectedAppointmentInfo.MedicalRecordID);
            frm.ShowDialog();

        }
    }
}
