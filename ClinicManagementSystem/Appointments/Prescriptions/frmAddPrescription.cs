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

namespace ClinicManagementSystem.Appointments.Prescriptions
{
    public partial class frmAddPrescription : Form
    {
        private clsPrescription _Prescription;

        private int _MedicalRecordID = -1;
        private clsMedicalRecord _MedicalRecord;

        public frmAddPrescription(int MedicalRecordID)
        {
            InitializeComponent();
            
            _MedicalRecordID = MedicalRecordID;
        }

        private void _ResetDefaultValues()
        {
            _MedicalRecord = clsMedicalRecord.Find(_MedicalRecordID);

            if( _MedicalRecord != null )
            {
                _Prescription = new clsPrescription();
                this.Text = "Add Prescription";

                lblPrescriptionID.Text = "???";
                lblMedicalRecordID.Text = _MedicalRecord.MedicalRecordID.ToString();
                txtMedicationName.Text = "";
                txtDosage.Text = "";
                txtFrequency.Text = "";
                dtpStartDate.Value = DateTime.Now;
                dtpEndDate.Value = DateTime.Now;
                txtSpecialInstructions.Text = "";
            }
          
        }

        
        private void frmAddPrescription_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Prescription.MedicalRecordID = _MedicalRecord.MedicalRecordID;
            _Prescription.MedicationName = txtMedicationName.Text.Trim();
            _Prescription.Dosage = txtDosage.Text.Trim();
            _Prescription.Frequency = txtFrequency.Text.Trim();
            _Prescription.StartDate = dtpStartDate.Value;
            _Prescription.EndDate = dtpEndDate.Value;
            _Prescription.SpecialInstructions = txtSpecialInstructions.Text.Trim();

            if (_Prescription.Save())
            {
                lblPrescriptionID.Text = _Prescription.PrescriptionID.ToString();

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
