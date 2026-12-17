using BusinessLayer;
using ClinicManagementSystem.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagementSystem.Appointments.Controls
{
    public partial class ctrlAppointmentCard : UserControl
    {
        private int _AppointmentID = -1;
        private clsAppointment _Appointment;
        private string _AppointmentStatus;

        public int AppointmentID
        {
            get { return _AppointmentID; }
        }

        public clsAppointment SelectedAppointmentInfo
        {
            get { return _Appointment; }
        }

        public string AppointmentStatus
        {
            set { lblStatus.Text = value; }
            get { return _AppointmentStatus; }
        }

        public ctrlAppointmentCard()
        {
            InitializeComponent();
        }

        public void ResetAppointmentInfo()
        {
            _AppointmentID = -1;
            lblAppointmentID.Text = "???";
            lblPatient.Text = "???";
            lblDoctor.Text = "???";
            lblVisitDate.Text = "???";
            lblStatus.Text = "???";
        }

        public void LoadAppointmenInfo(int AppointmentID)
        {
            _Appointment = clsAppointment.FindByAppointmentID(AppointmentID);

            if (_Appointment == null)
            {
                ResetAppointmentInfo();
                MessageBox.Show("No Appointment with ID = " + _AppointmentID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _AppointmentID = _Appointment.AppointmentID;
            lblAppointmentID.Text = _Appointment.AppointmentID.ToString();
            lblPatient.Text = _Appointment.PatientInfo.PersonInfo.FullName;
            lblDoctor.Text = _Appointment.DoctorInfo.PersonInfo.FullName;
            lblVisitDate.Text = _Appointment.AppointmentDateTime.ToString();
            _AppointmentStatus = _Appointment.StatusText;
            lblStatus.Text = _Appointment.StatusText;

        }


    }
}
