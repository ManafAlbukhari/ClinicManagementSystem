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

namespace ClinicManagementSystem.Patients
{
    public partial class frmAddUpdatePatient : Form
    {
        //Declare a delegate
        public delegate void DataBackEventHandler(object sender, int PatientID);

        //Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        private enum enMode { AddNew, Update }
        private enMode _Mode;

        private int _PatientID = -1;
        private clsPatient _Patient;

        public frmAddUpdatePatient()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdatePatient(int PatientID)
        {
            InitializeComponent();
            _PatientID = PatientID;
            _Mode = enMode.Update;
        }


        private void _ResetDefaultValues()
        {
            if (_Mode == enMode.AddNew)
            {
                _Patient = new clsPatient();
                this.Text = "Add New Patient";
                lblTitle.Text = this.Text;
            }
            else
            {
                this.Text = "Update Patient";
                lblTitle.Text = this.Text;
            }


        }

        private void _LoadData()
        {
            _Patient = clsPatient.Find(_PatientID);

            if (_Patient == null)
            {
                MessageBox.Show("No Patient with ID = " + _PatientID, "Patient Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblPatientID.Text = _Patient.PatientID.ToString();
            ctrlPersonCardWithFilter1.LoadPersonInfo(_Patient.PersonID);
            ctrlPersonCardWithFilter1.FilterEnbaled = false;
        }

        private void frmAddUpdatePatient_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we don't continue because the form is not valid
                MessageBox.Show("Some fields are not valid!, put mouse over the red icon",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Patient.PersonID = ctrlPersonCardWithFilter1.PersonID;

            if (_Patient.Save())
            {
                lblPatientID.Text = _Patient.PatientID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update Patient";
                this.Text = "Update Patient";
                ctrlPersonCardWithFilter1.FilterEnbaled = false;
                btnSave.Enabled = false;
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Trigger the event to send data back to the caller form.
                DataBack?.Invoke(this, _Patient.PatientID);

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void txt_Validating(object sender, CancelEventArgs e)
        {
            TextBox Temp = sender as TextBox;

            if (string.IsNullOrWhiteSpace(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(Temp, null);
            }

        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
