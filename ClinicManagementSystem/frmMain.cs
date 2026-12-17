using BusinessLayer;
using ClinicManagementSystem.Appointments;
using ClinicManagementSystem.Doctors;
using ClinicManagementSystem.Login;
using ClinicManagementSystem.Patients;
using ClinicManagementSystem.People;
using ClinicManagementSystem.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagementSystem
{
    public partial class frmMain : Form
    {
        frmLogin _frmLogin;
        private bool _IsSigningOut = false;

        private DataTable _dtAllTodayAppointment;
        public frmMain(frmLogin frm)
        {
            InitializeComponent();

            _frmLogin = frm;
        }

        private void patientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPatients frm = new frmListPatients();
            frm.ShowDialog();
        }

        private void doctorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDoctors frm = new frmListDoctors();
            frm.ShowDialog();
        }

        private void appointmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListAppointments frm = new frmListAppointments();
            frm.ShowDialog();

            frmMain_Load(null, null);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblCurrentUser.Text = "Welcome, " + clsGlobal.CurrentUser.Username;
            lblTodayDate.Text = DateTime.Now.ToLongDateString();

            clsAppointment.UpdateNoShowAppointments();
            
            _dtAllTodayAppointment = clsAppointment.GetAllTodayAppointments();

            dgvTodayAppointments.DataSource = _dtAllTodayAppointment;


            lblRecords.Text = dgvTodayAppointments.Rows.Count.ToString();

            if(dgvTodayAppointments.Rows.Count > 0)
            {
                dgvTodayAppointments.Columns["AppointmentID"].HeaderText = "Appointment ID";
                dgvTodayAppointments.Columns["AppointmentID"].Width = 90;

                dgvTodayAppointments.Columns["AppointmentDateTime"].HeaderText = "Appointment Date & Time";
                dgvTodayAppointments.Columns["AppointmentDateTime"].Width = 150;

                dgvTodayAppointments.Columns["PatientFullName"].HeaderText = "Patient Full Name";
                dgvTodayAppointments.Columns["PatientFullName"].Width = 250;

                dgvTodayAppointments.Columns["DoctorFullName"].HeaderText = "Doctor Full Name";
                dgvTodayAppointments.Columns["DoctorFullName"].Width = 250;

                dgvTodayAppointments.Columns["AppointmentStatus"].HeaderText = "Appointment Status";
                dgvTodayAppointments.Columns["AppointmentStatus"].Width = 120;
            }
        }

        private void accountSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _IsSigningOut = true;

            clsGlobal.CurrentUser = null;
            _frmLogin.Show();
            this.Close();
        }

        //this event runs automatically
        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_IsSigningOut)
                Application.Exit();
        }

        private void peopletoolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson();
            frm.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUsers frm1 = new frmListUsers();
            frm1.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmShowUserInfo frm1 = new frmShowUserInfo(clsGlobal.CurrentUser.UserID);
            frm1.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm1 = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frm1.ShowDialog();
        }
    }
}
