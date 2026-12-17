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

namespace ClinicManagementSystem.Patients.Controls
{
    public partial class ctrlPatientCard : UserControl
    {

        private int _PatientID = -1;
        private clsPatient _Patient;

        public int PatientID
        {
            get
            {
                return _PatientID;
            }
        }
        public clsPatient SelectedPatientInfo
        {
            get
            {
                return _Patient;
            }
        }

        public ctrlPatientCard()
        {
            InitializeComponent();
        }

        private void _LoadPatientImage()
        {
            if (_Patient.PersonInfo.Gender == 0)
                pbPatientImage.Image = Resources.Male_512;
            else
                pbPatientImage.Image = Resources.Female_512;

            string ImagePath = _Patient.PersonInfo.ImagePath;

            if(!string.IsNullOrWhiteSpace(ImagePath))
                if(File.Exists(ImagePath))
                    pbPatientImage.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this image: " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void _FillPatientInfo()
        {
            llEditPatientInfo.Enabled = true;
            _PatientID = _Patient.PatientID;
            lblPatientID.Text = _Patient.PatientID.ToString();
            lblName.Text = _Patient.PersonInfo.FullName;
            lblBirthdate.Text = _Patient.PersonInfo.Birthdate.ToShortDateString();
            lblGender.Text = _Patient.PersonInfo.Gender == 0 ? "Male" : "Female";
            lblGenderImage.Image = lblGender.Text == "Male" ? Resources.Man_32 : Resources.Woman_32;
            lblPhone.Text = _Patient.PersonInfo.Phone;
            lblEmail.Text = _Patient.PersonInfo.Email;
            lblAddress.Text = _Patient.PersonInfo.Address;
            lblNationality.Text = _Patient.PersonInfo.CountryInfo.CountryName;

            _LoadPatientImage();
        }

        public void ResetPatientInfo()
        {
            llEditPatientInfo.Enabled = false;
            _PatientID = -1;
            lblPatientID.Text = "???";
            lblName.Text = "???";
            lblBirthdate.Text = "???";
            lblGender.Text = "???";
            lblGenderImage.Image = Resources.Man_32;
            pbPatientImage.Image = Resources.Male_512;
            lblPhone.Text = "???";
            lblEmail.Text = "???";
            lblAddress.Text = "???";
            lblNationality.Text = "???";
        }

        public void LoadPatientInfo(int PatientID)
        {
            _Patient = clsPatient.Find(PatientID);

            if(_Patient == null)
            {
                ResetPatientInfo();
                MessageBox.Show("No Patient with ID = " + PatientID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPatientInfo();
        }

        public void LoadPatientInfo(string PatientName)
        {
            _Patient = clsPatient.Find(PatientID);

            if (_Patient == null)
            {
                ResetPatientInfo();
                MessageBox.Show("No Patient with ID = " + PatientID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPatientInfo();
        }

        private void llEditPatientInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePatient frm = new frmAddUpdatePatient(_PatientID);
            frm.DataBack += Frm_DataBack; //choice 1
            frm.ShowDialog();

            //Refresh
            //LoadPatientInfo(_PatientID); // choice 2
        }

        private void Frm_DataBack(object sender, int PatientID)
        {
            LoadPatientInfo(PatientID);
        }
    
    }
}
