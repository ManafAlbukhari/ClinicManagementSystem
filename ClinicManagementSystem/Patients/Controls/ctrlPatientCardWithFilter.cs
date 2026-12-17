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

namespace ClinicManagementSystem.Patients.Controls
{
    public partial class ctrlPatientCardWithFilter : UserControl
    {
        private int _PatientID = -1;
        public int PatientID
        {
            get
            {
                return ctrlPatientCard1.PatientID;
            }
        }

        private clsPatient _Patient;
        public clsPatient SelectedPatientInfo
        {
            get
            {
                return ctrlPatientCard1.SelectedPatientInfo;
            }
        }

        private bool _FilterEnbaled = true;
        public bool FilterEnbaled
        {
            set
            {
                _FilterEnbaled = value;
                gbFilter.Enabled = _FilterEnbaled;
            }

            get
            {
                return _FilterEnbaled;
            }
        }

        public ctrlPatientCardWithFilter()
        {
            InitializeComponent();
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

        private void ctrlPatientCard1_Load(object sender, EventArgs e)
        {
            
            _LoadAllPatientsInComboBox();
        }


        private void btnFind_Click(object sender, EventArgs e)
        {
           
        }


        private void cbPatients_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //if user select a patient from combo box then clear text box
            txtFilterValue.Clear();

            int PatientID = (int)cbPatients.SelectedValue;

            if (PatientID == 0)
                return;

            ctrlPatientCard1.LoadPatientInfo(PatientID);
        }

        private void btnAddNewPatient_Click(object sender, EventArgs e)
        {
            frmAddUpdatePatient frm = new frmAddUpdatePatient();
            frm.DataBack += Frm_DataBack;
            frm.ShowDialog();

            _LoadAllPatientsInComboBox();
        }

        private void Frm_DataBack(object sender, int PatientID)
        {
            cbPatients.SelectedIndex = 0;
            txtFilterValue.Text = PatientID.ToString();
            ctrlPatientCard1.LoadPatientInfo(PatientID);

            
        }

        private void txtFilterValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilterValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilterValue, "This field is required");
            }
            else
            {
                errorProvider1.SetError(txtFilterValue, null);
            }
        }

        public void LoadPatientInfo(int PatientID)
        {
            cbPatients.SelectedIndex = 0;
            txtFilterValue.Text = PatientID.ToString();

            ctrlPatientCard1.LoadPatientInfo(PatientID);
        }

    }
}
