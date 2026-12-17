using BusinessLayer;
using ClinicManagementSystem.Patients;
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

namespace ClinicManagementSystem.People
{
    public partial class ctrlPersonCard : UserControl
    {
        private int _PersonID = -1;
        private clsPerson _Person;

        public int PersonID
        {
            get
            {
                return _PersonID;
            }
        }
        public clsPerson SelectedPersonInfo
        {
            get
            {
                return _Person;
            }
        }

        public ctrlPersonCard()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {
            if (_Person.Gender == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            string ImagePath = _Person.ImagePath;

            if (!string.IsNullOrWhiteSpace(ImagePath))
                if (File.Exists(ImagePath))
                    pbPersonImage.ImageLocation = ImagePath;
                else
                    MessageBox.Show("Could not find this image: " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void _FillPersonInfo()
        {
            llEditPersonInfo.Enabled = true;
            _PersonID = _Person.PersonID;
            lblPersonID.Text = _Person.PersonID.ToString();
            lblName.Text = _Person.FullName;
            lblBirthdate.Text = _Person.Birthdate.ToShortDateString();
            lblGender.Text = _Person.Gender == 0 ? "Male" : "Female";
            lblGenderImage.Image = lblGender.Text == "Male" ? Resources.Man_32 : Resources.Woman_32;
            lblPhone.Text = _Person.Phone;
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblNationality.Text = _Person.CountryInfo.CountryName;

            _LoadPersonImage();
        }

        public void ResetPersonInfo()
        {
            llEditPersonInfo.Enabled = false;
            _PersonID = -1;
            lblPersonID.Text = "???";
            lblName.Text = "???";
            lblBirthdate.Text = "???";
            lblGender.Text = "???";
            lblGenderImage.Image = Resources.Man_32;
            pbPersonImage.Image = Resources.Male_512;
            lblPhone.Text = "???";
            lblEmail.Text = "???";
            lblAddress.Text = "???";
            lblNationality.Text = "???";
        }

        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPerson.Find(PersonID);

            if (_Person == null)
            {
                ResetPersonInfo();
                MessageBox.Show("No Person with ID = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPersonInfo();
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddUpdatePerson frm = new frmAddUpdatePerson(_PersonID);
            frm.DataBack += Frm_DataBack; //choice 1
            frm.ShowDialog();

            //Refresh
            //LoadPersonInfo(_PersonID); // choice 2
        }

        private void Frm_DataBack(object sender, int PersonID)
        {
            LoadPersonInfo(PersonID);
        }

    }
}
