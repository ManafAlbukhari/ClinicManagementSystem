using BusinessLayer;
using ClinicManagementSystem.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicManagementSystem.Doctors.Controls
{
    public partial class ctrlDoctorCard : UserControl
    {
        private int _DoctorID = -1;
        public int DoctorID
        {
            get { return _DoctorID; }
        }

        private clsDoctor _Doctor;
        public clsDoctor SelectedDoctorInfo
        {
            get { return _Doctor; }
        }
        public ctrlDoctorCard()
        {
            InitializeComponent();
        }

        public void ResetDoctorInfo()
        {
            llEditDoctorInfo.Enabled = false;
            _DoctorID = -1;
            lblDoctorID.Text = "???";
            lblName.Text = "???";
            lblBirthdate.Text = "???";
            lblGender.Text = "???";
            lblGenderImage.Image = Resources.Man_32;
            pbDoctorImage.Image = Resources.Male_512;
            lblPhone.Text = "???";
            lblEmail.Text = "???";
            lblAddress.Text = "???";
            lblNationality.Text = "???";
            lblSpecialization.Text = "???";
        }

        private void _LoadDoctorImage()
        {
            if (_Doctor.PersonInfo.Gender == 0)
                pbDoctorImage.Image = Resources.Male_512;
            else
                pbDoctorImage.Image = Resources.Female_512;

            string ImagePath = _Doctor.PersonInfo.ImagePath;

            if (!string.IsNullOrWhiteSpace(ImagePath))
            {
                if(File.Exists(ImagePath))
                    pbDoctorImage.ImageLocation = _Doctor.PersonInfo.ImagePath;
                else
                    MessageBox.Show("Could not find this image: " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _FillDoctorInfo()
        {
            llEditDoctorInfo.Enabled = true;
            _DoctorID = _Doctor.DoctorID;
            lblDoctorID.Text = _Doctor.DoctorID.ToString();
            lblName.Text = _Doctor.PersonInfo.FullName;
            lblBirthdate.Text = _Doctor.PersonInfo.Birthdate.ToShortDateString();
            lblGender.Text = _Doctor.PersonInfo.Gender == 0 ? "Male" : "Female";
            lblGenderImage.Image = lblGender.Text == "Male" ? Resources.Man_32 : Resources.Woman_32;
            lblPhone.Text = _Doctor.PersonInfo.Phone;
            lblEmail.Text = _Doctor.PersonInfo.Email;
            lblAddress.Text = _Doctor.PersonInfo.Address;
            lblNationality.Text = _Doctor.PersonInfo.CountryInfo.CountryName;
            lblSpecialization.Text = _Doctor.Specialization;
            _LoadDoctorImage();
        }

        public void LoadDoctorInfo(int DoctorID)
        {
            _DoctorID = DoctorID;
            _Doctor = clsDoctor.Find(_DoctorID);

            if(_Doctor == null )
            {
                ResetDoctorInfo();
                MessageBox.Show("No Doctor with ID = " + _DoctorID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillDoctorInfo();
        }

        private void llEditDoctorInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdateDoctor frm = new frmAddUpdateDoctor(_DoctorID);

            frm.DataBack += Frm_DataBack;
            frm.ShowDialog();
        }

        private void Frm_DataBack(object sender, int DoctorID)
        {
            LoadDoctorInfo(DoctorID);
        }
    }
}
