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

namespace ClinicManagementSystem.Users
{
    public partial class frmListUsers : Form
    {
        private static DataTable _dtAllUsers;

        private void _ManageUsersList()
        {
            _dtAllUsers = clsUser.GetAllUsers();
            dgvUsers.DataSource = _dtAllUsers;
            lblRecords.Text = _dtAllUsers.Rows.Count.ToString();

            if (dgvUsers.Rows.Count > 0)
            {
                dgvUsers.Columns[0].HeaderText = "User ID";
                dgvUsers.Columns[0].Width = 110;

                dgvUsers.Columns[1].HeaderText = "Person ID";
                dgvUsers.Columns[1].Width = 120;

                dgvUsers.Columns[2].HeaderText = "Full Name";
                dgvUsers.Columns[2].Width = 350;

                dgvUsers.Columns[3].HeaderText = "Username";
                dgvUsers.Columns[3].Width = 120;

                dgvUsers.Columns[4].HeaderText = "Is Active";
                dgvUsers.Columns[4].Width = 120;
            }

        }

        private void _RefreshUsersList()
        {
            _dtAllUsers = clsUser.GetAllUsers();


            dgvUsers.DataSource = _dtAllUsers;
            lblRecords.Text = dgvUsers.Rows.Count.ToString();
        }
        private void _FillComboBox()
        {
            cbFilter.Items.Add("None");
            cbFilter.Items.Add("User ID");
            cbFilter.Items.Add("Person ID");
            cbFilter.Items.Add("Full Name");
            cbFilter.Items.Add("Username");
            cbFilter.Items.Add("Is Active");

            cbFilter.SelectedIndex = 0;
        }

        private string GetColumnFromComboBox()
        {
            //Map ComboBox to Real Column Name
            switch (cbFilter.Text)
            {
                case "User ID":
                    return "UserID";

                case "Person ID":
                    return "PersonID";

                case "Full Name":
                    return "FullName";

                case "Username":
                    return "UserName";

                case "Is Active":
                    return "IsActive";

                default:
                    return "None";

            }
        }

        public frmListUsers()
        {
            InitializeComponent();
        }

        private void frmListUsers_Load(object sender, EventArgs e)
        {
            _ManageUsersList();
            _FillComboBox();

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllUsers == null)
                return;

            string filterText = txtFilter.Text.Trim();
            string columnName = GetColumnFromComboBox();


            if (string.IsNullOrWhiteSpace(filterText) || columnName == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblRecords.Text = dgvUsers.Rows.Count.ToString();
                return;
            }



            //Apply Filter

            if (columnName == "PersonID" || columnName == "UserID")
            {
                if (int.TryParse(filterText, out int number))
                    _dtAllUsers.DefaultView.RowFilter = $"[{columnName}] = {filterText}";
                else
                {
                    txtFilter.Text = string.Empty;
                    txtFilter.Focus();
                }
            }
            else
                _dtAllUsers.DefaultView.RowFilter = $"[{columnName}] LIKE '%{filterText}%'";

            lblRecords.Text = dgvUsers.Rows.Count.ToString();

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            //check Is Active was chosen from cbFilter then make cbIsActive visible and make txtFilter invisible
            if (cbFilter.Text == "Is Active")
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;

            }
            else
            {
                txtFilter.Visible = (cbFilter.Text != "None");
                cbIsActive.Visible = false;

                txtFilter.Text = "";
                txtFilter.Focus();
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbIsActive.Text)
            {
                case "All":
                    _dtAllUsers.DefaultView.RowFilter = "";
                    break;

                case "Yes":
                    _dtAllUsers.DefaultView.RowFilter = $"[IsActive] = 1";
                    break;

                case "No":
                    _dtAllUsers.DefaultView.RowFilter = $"[IsActive] = 0";
                    break;
            }

            lblRecords.Text = dgvUsers.Rows.Count.ToString();

        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            Form frm1 = new frmAddUpdateUser();
            frm1.ShowDialog();

            _RefreshUsersList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;
            frmAddUpdateUser frm1 = new frmAddUpdateUser(UserID);
            frm1.ShowDialog();

            _RefreshUsersList();

            //another way to do refresh
            frmListUsers_Load(null, null);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are you sure you want to delete User [" + UserID + "]", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsUser.DeleteUser(UserID))
                {
                    MessageBox.Show("User Deleted Successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //_RefreshUsersList();
                    frmListUsers_Load(null, null);
                }

                else
                    MessageBox.Show("User was not deleted because it has data linked to it.", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm1 = new frmChangePassword((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm1.ShowDialog();

            _RefreshUsersList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowUserInfo frm1 = new frmShowUserInfo((int)dgvUsers.CurrentRow.Cells[0].Value);
            frm1.ShowDialog();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm1 = new frmAddUpdateUser();
            frm1.ShowDialog();

            _RefreshUsersList();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

        }

      
    }
}
