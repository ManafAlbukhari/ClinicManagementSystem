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

namespace ClinicManagementSystem.Doctors
{
    public partial class frmAddUpdateDoctor : Form
    {
        public delegate void DataBackEventHandler(object sender, int DoctorID);
        public event DataBackEventHandler DataBack;

        private enum enMode { AddNew, Update};
        private enMode _Mode = enMode.AddNew;

        private int _DoctorID = -1;
        private clsDoctor _Doctor;

        public frmAddUpdateDoctor()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateDoctor(int DoctorID)
        {
            InitializeComponent();
            _DoctorID = DoctorID;
            _Mode = enMode.Update;
        }

        private void _ResetDefaultValues()
        {
            if (_Mode == enMode.AddNew)
            {
                _Doctor = new clsDoctor();
                this.Text = "Add New Doctor";
                lblTitle.Text = this.Text;
            }
            else
            {
                this.Text = "Update Doctor";
                lblTitle.Text = this.Text;
            }

            txtSpecialization.Text = "";
        }

        private void _LoadData()
        {
            _Doctor = clsDoctor.Find(_DoctorID);

            if(_Doctor == null)
            {
                MessageBox.Show("No Doctor with ID = " + _DoctorID, "Doctor Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblDoctorID.Text = _Doctor.DoctorID.ToString();
            txtSpecialization.Text = _Doctor.Specialization.ToString();
            ctrlPersonCardWithFilter1.LoadPersonInfo(_Doctor.PersonID);
            ctrlPersonCardWithFilter1.FilterEnbaled = false;
          
        }

        private void frmAddUpdateDoctor_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if(_Mode == enMode.Update)
                _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valid!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _Doctor.PersonID = ctrlPersonCardWithFilter1.PersonID;
            _Doctor.Specialization = txtSpecialization.Text.Trim();

            if(_Doctor.Save())
            {
                lblDoctorID.Text = _Doctor.DoctorID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update Doctor";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DataBack?.Invoke(this, _Doctor.DoctorID);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
