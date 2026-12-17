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

namespace ClinicManagementSystem.Doctors
{
    public partial class frmListDoctors : Form
    {
        private DataTable _dtAllDoctors;
        public frmListDoctors()
        {
            InitializeComponent();
        }

        private void _RefreshDoctorsList()
        {
            _dtAllDoctors = clsDoctor.GetAllDoctors();
            dgvAllDoctors.DataSource = _dtAllDoctors;

            lblRecords.Text = dgvAllDoctors.Rows.Count.ToString();
        }

        private void frmListDoctors_Load(object sender, EventArgs e)
        {
            _dtAllDoctors = clsDoctor.GetAllDoctors();
            dgvAllDoctors.DataSource = _dtAllDoctors;

            dgvAllDoctors.Font = new Font(dgvAllDoctors.Font.FontFamily, 10);

            lblRecords.Text = dgvAllDoctors.Rows.Count.ToString();

            cbFilter.SelectedIndex = 0;

            if (dgvAllDoctors.Rows.Count > 0)
            {   
                dgvAllDoctors.Columns["DoctorID"].HeaderText = "Doctor ID";
                dgvAllDoctors.Columns["DoctorID"].Width = 70;
                
                dgvAllDoctors.Columns["PersonID"].HeaderText = "Person ID";
                dgvAllDoctors.Columns["PersonID"].Width = 70;
                
                dgvAllDoctors.Columns["FullName"].HeaderText = "Full Name";
                dgvAllDoctors.Columns["FullName"].Width = 300;
                
                dgvAllDoctors.Columns["DateOfBirth"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvAllDoctors.Columns["DateOfBirth"].HeaderText = "Date Of Birth";
                dgvAllDoctors.Columns["DateOfBirth"].Width = 120;
                
                dgvAllDoctors.Columns["GenderCaption"].HeaderText = "Gender";
                dgvAllDoctors.Columns["GenderCaption"].Width = 70;
                
                dgvAllDoctors.Columns["Phone"].HeaderText = "Phone";
                dgvAllDoctors.Columns["Phone"].Width = 120;
                
                dgvAllDoctors.Columns["Email"].HeaderText = "Email";
                dgvAllDoctors.Columns["Email"].Width = 170;

                dgvAllDoctors.Columns["Address"].HeaderText = "Address";
                dgvAllDoctors.Columns["Address"].Width = 150;

                dgvAllDoctors.Columns["Nationality"].HeaderText = "Nationality";
                dgvAllDoctors.Columns["Nationality"].Width = 150;

                dgvAllDoctors.Columns["Specialization"].HeaderText = "Specialization";
                dgvAllDoctors.Columns["Specialization"].Width = 150;
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilter.Text != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }
        }

        private string _GetColumnNameFromComboBox()
        {
            switch (cbFilter.Text)
            {
                case "Doctor ID":
                    return "DoctorID";

                case "Person ID":
                    return "PersonID";

                case "Name":
                    return "FullName";

                case "Gender":
                    return "GenderCaption";

                case "Nationality":
                    return "Nationality";

                case "Specialization":
                    return "Specialization";

                default:
                    return "None";
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllDoctors == null)
                return;

            string FilterValueText = txtFilterValue.Text.Trim();
            string ColumnName = _GetColumnNameFromComboBox();

            if (string.IsNullOrWhiteSpace(FilterValueText))
            {
                _dtAllDoctors.DefaultView.RowFilter = "";
                lblRecords.Text = dgvAllDoctors.Rows.Count.ToString();
                return;
            }

            if (ColumnName == "DoctorID" || ColumnName == "PersonID")
            {
                if (int.TryParse(FilterValueText, out int Number))
                    _dtAllDoctors.DefaultView.RowFilter = $"[{ColumnName}] = {FilterValueText}";
                else
                {
                    txtFilterValue.Text = "";
                    txtFilterValue.Focus();
                }
            }
            else if (ColumnName == "GenderCaption")
            {
                _dtAllDoctors.DefaultView.RowFilter =
                    $"[{ColumnName}] = '{FilterValueText}'";
            }

            else
                _dtAllDoctors.DefaultView.RowFilter = $"[{ColumnName}] LIKE '%{FilterValueText}%'";

            lblRecords.Text = dgvAllDoctors.Rows.Count.ToString();
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {
            frmAddUpdateDoctor frm = new frmAddUpdateDoctor();
            frm.ShowDialog();

            _RefreshDoctorsList();
        }

        private void addNewPatientToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAddUpdateDoctor frm = new frmAddUpdateDoctor();
            frm.ShowDialog();

            _RefreshDoctorsList();
        }

        private void editPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DoctorID = (int)dgvAllDoctors.CurrentRow.Cells[0].Value;
            frmAddUpdateDoctor frm = new frmAddUpdateDoctor(DoctorID);
            frm.ShowDialog();

            _RefreshDoctorsList();
        }

        private void deletePatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DoctorID = (int)dgvAllDoctors.CurrentRow.Cells[0].Value;

            clsDoctor Doctor = clsDoctor.Find(DoctorID);

            if(MessageBox.Show("Do you want to delete this Doctor with ID: " + DoctorID, "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
            { 
                //Perform Delete and refresh

                if (clsDoctor.DeleteDoctor(DoctorID))
                {
                    if (!string.IsNullOrWhiteSpace(Doctor.PersonInfo.ImagePath) && File.Exists(Doctor.PersonInfo.ImagePath))
                        File.Delete(Doctor.PersonInfo.ImagePath);

                    MessageBox.Show("Doctor Deleted Successfully!", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshDoctorsList();
                }
                else
                    MessageBox.Show("Doctor was not deleted because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DoctorID = (int)dgvAllDoctors.CurrentRow.Cells[0].Value;

            frmShowDoctorDetails frm = new frmShowDoctorDetails(DoctorID);
            frm.ShowDialog();

            _RefreshDoctorsList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void addNewPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblRecords_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void dgvAllDoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pbDoctor_Click(object sender, EventArgs e)
        {

        }
    }
}
