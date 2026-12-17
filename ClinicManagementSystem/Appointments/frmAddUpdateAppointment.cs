using BusinessLayer;
using ClinicManagementSystem.Doctors;
using ClinicManagementSystem.Doctors.Controls;
using ClinicManagementSystem.Patients;
using ClinicManagementSystem.Patients.Controls;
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
    public partial class frmAddUpdateAppointment : Form
    {
        private enum enMode { AddNew, Update};
        private enMode _Mode;

        private int _AppointmentID = -1;

        private clsAppointment _Appointment;

        private clsPatient _Patient;

        private clsDoctor _Doctor;

        public frmAddUpdateAppointment()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateAppointment(int AppointmentID)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
            _Mode = enMode.Update;
        }

        private void _LoadAllPatientsInComboBox()
        {
            DataTable dtPatients = clsPatient.GetAllPatients();

            DataRow Row = dtPatients.NewRow();
            Row["PatientID"] = 0;
            Row["PersonID"] = 0;
            Row["FullName"] = "--Select Patient--";
            Row["DateOfBirth"] = DateTime.Now;
            Row["GenderCaption"] = "";
            Row["Phone"] = "";
            Row["Nationality"] = "";

            dtPatients.Rows.InsertAt(Row, 0);

            cbPatients.DataSource = dtPatients;
            cbPatients.DisplayMember = "FullName";
            cbPatients.ValueMember = "PatientID";

        }

        private void _LoadAllDoctorsInComboBox()
        {
            DataTable dtDoctors = clsDoctor.GetAllDoctors();

            DataRow Row = dtDoctors.NewRow();
            Row["DoctorID"] = 0;
            Row["PersonID"] = 0;
            Row["FullName"] = "--Select Doctor--";
            Row["DateOfBirth"] = DateTime.Now;
            Row["GenderCaption"] = "";
            Row["Phone"] = "";
            Row["Nationality"] = "";

            dtDoctors.Rows.InsertAt(Row, 0);

            cbDoctors.DataSource = dtDoctors;
            cbDoctors.DisplayMember = "FullName";
            cbDoctors.ValueMember = "DoctorID";
        }
       
        private void _ResetDefaultValues()
        {
            _LoadAllPatientsInComboBox();
            _LoadAllDoctorsInComboBox();

            if(_Mode == enMode.AddNew)
            {
                _Appointment = new clsAppointment();

                this.Text = "Add New Appointment";
                lblTitle.Text = this.Text;
                llPatientDetails.Enabled = false;
                llDoctorDetails.Enabled = false;
            }
            else
            {
                this.Text = "Update Appointment";
                lblTitle.Text = this.Text;
                
            }

            lblAppointmentID.Text = "";
            dtpAppointmentDate.MinDate = DateTime.Today.AddHours(9);
            dtpAppointmentDate.Value = dtpAppointmentDate.MinDate;
            dtpAppointmentDate.MaxDate = DateTime.Today.AddMonths(3);

            lblStatus.Text = "";
            
        }

        private void _LoadAppointmentData()
        {
            _Appointment = clsAppointment.FindByAppointmentID(_AppointmentID);

            if(_Appointment == null)
            {
                MessageBox.Show("No Appointment with ID = " + _AppointmentID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblAppointmentID.Text = _Appointment.AppointmentID.ToString();

            lblPatientName.Text = _Appointment.PatientInfo.PersonInfo.FullName;
            lblDoctorName.Text = _Appointment.DoctorInfo.PersonInfo.FullName;
            dtpAppointmentDate.Text = _Appointment.AppointmentDateTime.ToString();
            lblStatus.Text = _Appointment.StatusText;

            cbPatients.SelectedValue = _Appointment.PatientID;
            lblPatientID.Text = _Appointment.PatientID.ToString();
            cbPatients.Enabled = false;
            btnAddNewPatient.Enabled = false;

            cbDoctors.SelectedValue = _Appointment.DoctorID;
            lblDoctorID.Text = _Appointment.DoctorID.ToString();
            cbDoctors.Enabled = false;
        }
       
        private void frmAddUpdateAppointment_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_Mode == enMode.Update)
                _LoadAppointmentData();
        }

        private void cbPatients_SelectionChangeCommitted(object sender, EventArgs e)
        {
            cbPatients.DroppedDown = false;

            int PatientID = (int)cbPatients.SelectedValue;
            
            
            if (PatientID == 0)
            {
                lblPatientID.Text = "";
                lblPatientName.Text = "";
                llPatientDetails.Enabled = false;
                return;
            }

            _Patient = clsPatient.Find(PatientID);

            if (_Patient == null)
            {
                MessageBox.Show("No Patient with ID = " + PatientID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            lblPatientID.Text = _Patient.PatientID.ToString();
            lblPatientName.Text = _Patient.PersonInfo.FullName;
            llPatientDetails.Enabled = true;
        }

        private void cbDoctors_SelectionChangeCommitted(object sender, EventArgs e)
        {
            cbDoctors.DroppedDown = false;

            int DoctorID = (int)cbDoctors.SelectedValue;

            if (DoctorID == 0)
            {
                lblDoctorID.Text = "";
                lblDoctorName.Text = "";
                lblSpecialization.Text = "";
                llDoctorDetails.Enabled = true;
                return;
            }

            _Doctor = clsDoctor.Find(DoctorID);

            if (_Doctor == null)
            {
                MessageBox.Show("No Doctor with ID = " + DoctorID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDoctorID.Text = _Doctor.DoctorID.ToString();
            lblDoctorName.Text = _Doctor.PersonInfo.FullName;
            lblSpecialization.Text = _Doctor.Specialization;
            llDoctorDetails.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valid!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(_Patient.PersonID == _Doctor.PersonID)
            {
                MessageBox.Show("Error: The person ID and the doctor ID are identical", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (clsAppointment.IsDoctorBusy(Convert.ToInt32(lblDoctorID.Text.Trim()), dtpAppointmentDate.Value))
            {
                MessageBox.Show("Doctor already has an appointment at this time", "Not Available",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //fill appointment object
            _Appointment.PatientID = Convert.ToInt32(lblPatientID.Text.Trim());
            _Appointment.DoctorID = Convert.ToInt32(lblDoctorID.Text.Trim());
            _Appointment.AppointmentDateTime = dtpAppointmentDate.Value;

            if(_Appointment.AppointmentStatus != clsAppointment.enAppointmentStatus.Confirmed)
                _Appointment.AppointmentStatus = clsAppointment.enAppointmentStatus.Pending;

            if (_Appointment.Save())
            {
                lblAppointmentID.Text = _Appointment.AppointmentID.ToString();
                lblStatus.Text = _Appointment.StatusText;
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update Appointment";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        
        }

        private void cbPatients_Validating(object sender, CancelEventArgs e)
        {
            if(cbPatients.SelectedIndex == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbPatients, "Please Choose A Patient");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(cbPatients, null);

            }
        }

        private void cbDoctors_Validating(object sender, CancelEventArgs e)
        {
            if (cbDoctors.SelectedIndex == 0)
            {
                e.Cancel = true;
                errorProvider1.SetError(cbDoctors, "Please Choose A Doctor");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(cbDoctors, null);

            }
        }

        private void btnAddNewPatient_Click(object sender, EventArgs e)
        {
            frmAddUpdatePatient frm = new frmAddUpdatePatient();
            frm.ShowDialog();
        }

        private void llPatientDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmShowPatientDetails frm = new frmShowPatientDetails(Convert.ToInt32(lblPatientID.Text.Trim()));
            frm.ShowDialog();

        }

        private void llDoctorDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDoctorDetails frm = new frmShowDoctorDetails(Convert.ToInt32(lblDoctorID.Text.Trim()));
            frm.ShowDialog();
        }
    }
}
