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

namespace ClinicManagementSystem.Doctors
{
    public partial class frmShowDoctorDetails : Form
    {
        private int _DoctorID = -1;
        private clsDoctor _Doctor;

        private static DataTable _dtAllDoctorAppointments;

        private DataTable _dtDoctorAppointments;

        public frmShowDoctorDetails(int DoctorID)
        {
            InitializeComponent();

            _DoctorID = DoctorID;
        }

        private void _GetDoctorAppointments()
        {
            if (!clsAppointment.DoesDoctorHaveAppointment(_Doctor.DoctorID))
            {
                return;
            }

            _dtAllDoctorAppointments = clsAppointment.GetAllDoctorAppointments(_Doctor.DoctorID);

            _dtDoctorAppointments = _dtAllDoctorAppointments.DefaultView.ToTable(false, "AppointmentID",
            "PatientFullName", "DoctorFullName", "AppointmentDateTime", "AppointmentStatus");


            dgvDoctorAppointments.DataSource = _dtDoctorAppointments;

            if (dgvDoctorAppointments.Rows.Count > 0)
            {

                dgvDoctorAppointments.Columns["AppointmentID"].HeaderText = "Appointment ID";
                dgvDoctorAppointments.Columns["AppointmentID"].Width = 100;

                dgvDoctorAppointments.Columns["PatientFullName"].HeaderText = "Patient FullName";
                dgvDoctorAppointments.Columns["PatientFullName"].Width = 250;

                dgvDoctorAppointments.Columns["DoctorFullName"].HeaderText = "Doctor FullName";
                dgvDoctorAppointments.Columns["DoctorFullName"].Width = 250;

                dgvDoctorAppointments.Columns["AppointmentDateTime"].HeaderText = "Appointment Date & Time";
                dgvDoctorAppointments.Columns["AppointmentDateTime"].Width = 150;

                dgvDoctorAppointments.Columns["AppointmentStatus"].HeaderText = "Appointment Status";
                dgvDoctorAppointments.Columns["AppointmentStatus"].Width = 120;
            }
        }

        private void frmShowDoctorDetails_Load(object sender, EventArgs e)
        {
            _Doctor = clsDoctor.Find(_DoctorID);

            if(_Doctor != null)
            {
                lblDoctorID.Text = _Doctor.DoctorID.ToString();
                lblSpecialization.Text = _Doctor.Specialization;
                ctrlPersonCard1.LoadPersonInfo(_Doctor.PersonID);
                _GetDoctorAppointments();
            }
        }

    }
}
