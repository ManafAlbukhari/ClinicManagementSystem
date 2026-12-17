using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagementSystem.Patients
{
    public partial class frmShowPatientDetails : Form
    {
        private int _PatientID = -1;
        private clsPatient _Patient;

        private static DataTable _dtAllPatientAppointments;

        private DataTable _dtPatientAppointments;
        private DataTable _dtPatientMedicalRecords;
        private DataTable _dtPatientPrescriptions;
        public frmShowPatientDetails(int PatientID)
        {
            InitializeComponent();
            _PatientID = PatientID;
        }

        private void _GetPatientAppointments()
        {
            if (!clsAppointment.DoesPatientHaveAppointment(_Patient.PatientID))
            {
                return;
            }

            _dtAllPatientAppointments = clsAppointment.GetAllPatientAppointments(_Patient.PatientID);

            _dtPatientAppointments = _dtAllPatientAppointments.DefaultView.ToTable(false, "AppointmentID",
            "PatientFullName", "DoctorFullName", "AppointmentDateTime", "AppointmentStatus");


            dgvPatientAppointments.DataSource = _dtPatientAppointments;

            if (dgvPatientAppointments.Rows.Count > 0)
            {

                dgvPatientAppointments.Columns["AppointmentID"].HeaderText = "Appointment ID";
                dgvPatientAppointments.Columns["AppointmentID"].Width = 100;

                dgvPatientAppointments.Columns["PatientFullName"].HeaderText = "Patient FullName";
                dgvPatientAppointments.Columns["PatientFullName"].Width = 250;

                dgvPatientAppointments.Columns["DoctorFullName"].HeaderText = "Doctor FullName";
                dgvPatientAppointments.Columns["DoctorFullName"].Width = 250;

                dgvPatientAppointments.Columns["AppointmentDateTime"].HeaderText = "Appointment Date & Time";
                dgvPatientAppointments.Columns["AppointmentDateTime"].Width = 150;

                dgvPatientAppointments.Columns["AppointmentStatus"].HeaderText = "Appointment Status";
                dgvPatientAppointments.Columns["AppointmentStatus"].Width = 120;
            }
        }

        private void _GetPatientMedicalRecords()
        {
            if (!clsMedicalRecord.DoesPatientHaveMedicalRecord(_Patient.PatientID))
                return;

            _dtPatientMedicalRecords = clsMedicalRecord.GetAllPatientMedicalRecords(_Patient.PatientID);
            dgvPatientMedicalRecords.DataSource = _dtPatientMedicalRecords;

            if(dgvPatientMedicalRecords.Rows.Count > 0)
            {
                dgvPatientMedicalRecords.Columns["MedicalRecordID"].HeaderText = "Medical Record";
                dgvPatientMedicalRecords.Columns["MedicalRecordID"].Width = 100;

                dgvPatientMedicalRecords.Columns["AppointmentDateTime"].HeaderText = "Appointment Date & Time";
                dgvPatientMedicalRecords.Columns["AppointmentDateTime"].Width = 150;

                dgvPatientMedicalRecords.Columns["DoctorFullName"].HeaderText = "Doctor Name";
                dgvPatientMedicalRecords.Columns["DoctorFullName"].Width = 250;

                dgvPatientMedicalRecords.Columns["VisitDescription"].HeaderText = "Visit Description";
                dgvPatientMedicalRecords.Columns["VisitDescription"].Width = 270;

                dgvPatientMedicalRecords.Columns["Diagnosis"].HeaderText = "Diagnosis";
                dgvPatientMedicalRecords.Columns["Diagnosis"].Width = 170;

                dgvPatientMedicalRecords.Columns["AdditionalNotes"].Visible = false;
                dgvPatientMedicalRecords.Columns["PatientID"].Visible = false;
            }
        }

        private void _GetPatientPrescriptions()
        {
           
            _dtPatientPrescriptions = clsPrescription.GetAllPatientPrescriptions(_Patient.PatientID);
            dgvPrescriptions.DataSource = _dtPatientPrescriptions;

        }

        private void frmShowPatientDetails_Load(object sender, EventArgs e)
        {
            _Patient = clsPatient.Find(_PatientID);

            if (_Patient != null)
            {
                lblPatientID.Text = _Patient.PatientID.ToString();
                ctrlPersonCard1.LoadPersonInfo(_Patient.PersonID);

                _GetPatientAppointments();
                _GetPatientMedicalRecords();
                _GetPatientPrescriptions();
            }
           
        }

      
    }
}
