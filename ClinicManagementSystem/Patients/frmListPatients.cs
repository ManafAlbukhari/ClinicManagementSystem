using BusinessLayer;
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
    public partial class frmListPatients : Form
    {
        private DataTable _dtAllPatients;

        public frmListPatients()
        {
            InitializeComponent();
        }

        private void _RefreshPatientsList()
        {
            _dtAllPatients = clsPatient.GetAllPatients();
            dgvAllPatients.DataSource = _dtAllPatients;

            lblRecords.Text = dgvAllPatients.Rows.Count.ToString();
        }

        private void frmListPatients_Load(object sender, EventArgs e)
        {
            _dtAllPatients = clsPatient.GetAllPatients();

            dgvAllPatients.DataSource = _dtAllPatients;

            dgvAllPatients.Font = new Font(dgvAllPatients.Font.FontFamily, 10);

            lblRecords.Text = dgvAllPatients.Rows.Count.ToString();

            cbFilter.SelectedIndex = 0;

            if (dgvAllPatients.Rows.Count > 0)
            {
                dgvAllPatients.Columns["PatientID"].HeaderText = "Patient ID";
                dgvAllPatients.Columns["PatientID"].Width = 70;

                dgvAllPatients.Columns["PersonID"].HeaderText = "Person ID";
                dgvAllPatients.Columns["PersonID"].Width = 70;

                dgvAllPatients.Columns["FullName"].HeaderText = "Full Name";
                dgvAllPatients.Columns["FullName"].Width = 300;

                dgvAllPatients.Columns["DateOfBirth"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvAllPatients.Columns["DateOfBirth"].HeaderText = "Date Of Birth";
                dgvAllPatients.Columns["DateOfBirth"].Width = 120;

                dgvAllPatients.Columns["GenderCaption"].HeaderText = "Gender";
                dgvAllPatients.Columns["GenderCaption"].Width = 70;

                dgvAllPatients.Columns["Phone"].HeaderText = "Phone";
                dgvAllPatients.Columns["Phone"].Width = 120;

                dgvAllPatients.Columns["Email"].HeaderText = "Email";
                dgvAllPatients.Columns["Email"].Width = 170;

                dgvAllPatients.Columns["Address"].HeaderText = "Address";
                dgvAllPatients.Columns["Address"].Width = 150;

                dgvAllPatients.Columns["Nationality"].HeaderText = "Nationality";
                dgvAllPatients.Columns["Nationality"].Width = 150;

            }
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            frmAddUpdatePatient frm = new frmAddUpdatePatient();
            frm.ShowDialog();

            _RefreshPatientsList();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilter.Text != "None");

            if(txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private string _GetColumnNameFromComboBox()
        {
            switch(cbFilter.Text)
            {
                case "Patient ID":
                    return "PatientID";

                case "Person ID":
                    return "PersonID";

                case "Name":
                    return "FullName";

                case "Gender":
                    return "GenderCaption";

                case "Nationality":
                    return "Nationality";

                default:
                    return "None";
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllPatients == null)
                return;

            string FilterValueText = txtFilterValue.Text.Trim();
            string ColumnName = _GetColumnNameFromComboBox();

            if (string.IsNullOrWhiteSpace(FilterValueText))
            {
                _dtAllPatients.DefaultView.RowFilter = "";
                lblRecords.Text = dgvAllPatients.Rows.Count.ToString();
                return;
            }

            if (ColumnName == "PatientID" || ColumnName == "PersonID")
            {
                if (int.TryParse(FilterValueText, out int Number))
                    _dtAllPatients.DefaultView.RowFilter = $"[{ColumnName}] = {FilterValueText}";
                else
                {
                    txtFilterValue.Text = "";
                    txtFilterValue.Focus();
                }
            }
            else if (ColumnName == "GenderCaption")
            {
                _dtAllPatients.DefaultView.RowFilter =
                    $"[{ColumnName}] = '{FilterValueText}'";
            }

            else
                _dtAllPatients.DefaultView.RowFilter = $"[{ColumnName}] LIKE '%{FilterValueText}%'";

            lblRecords.Text = dgvAllPatients.Rows.Count.ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PatientID = (int)dgvAllPatients.CurrentRow.Cells[0].Value;

            frmShowPatientDetails frm = new frmShowPatientDetails(PatientID);
            frm.ShowDialog();

            _RefreshPatientsList();
        }

        private void addNewPatientToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddUpdatePatient frm = new frmAddUpdatePatient();
            frm.ShowDialog();

            _RefreshPatientsList();
        }

        private void editPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PatientID = (int)dgvAllPatients.CurrentRow.Cells[0].Value;

            frmAddUpdatePatient frm = new frmAddUpdatePatient(PatientID);
            frm.ShowDialog();

            _RefreshPatientsList();
        }

        private void deletePatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PatientID = (int)dgvAllPatients.CurrentRow.Cells[0].Value;
           
            clsPatient Patient = clsPatient.Find(PatientID);

            if (MessageBox.Show("Do you want to delete this Patient with ID: " + PatientID, "Delete", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //Perform Delete and refresh

                if (clsPatient.DeletePatient(PatientID))
                {
                    if(!string.IsNullOrWhiteSpace(Patient.PersonInfo.ImagePath) && File.Exists(Patient.PersonInfo.ImagePath))
                        File.Delete(Patient.PersonInfo.ImagePath);

                    MessageBox.Show("Patient Deleted Successfully!", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshPatientsList();
                }
                else
                    MessageBox.Show("Patient was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void dgvAllPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
