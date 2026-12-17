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

namespace ClinicManagementSystem.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string Username = "", Password = "";
            if (clsGlobal.GetStoredCredential(ref Username, ref Password))
            {
                txtUsername.Text = Username;
                txtPassword.Text = Password;
                chkRememberMe.Checked = true;
            }
            else
                chkRememberMe.Checked = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string Username = txtUsername.Text.Trim();
            string Password = txtPassword.Text.Trim();

            clsUser User = clsUser.FindByUsernameAndPassword(Username, Password);

            if (User == null)
            {
                txtUsername.Focus();
                MessageBox.Show("Invalid Username/Password", "Wrong Credintials",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(!User.IsActive)
            {
                txtUsername.Focus();
                MessageBox.Show("Your account is not Active. Please contact your admin", "Deactivated",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (chkRememberMe.Checked)
            {
                //Store Username and Password
                clsGlobal.RememberUsernameAndPassword(Username, Password);
            }
            else
            {
                //Store empty Username and Password
                clsGlobal.RememberUsernameAndPassword("", "");
            }

            clsGlobal.CurrentUser = User;
            this.Hide();
            frmMain frm1 = new frmMain(this);
            frm1.ShowDialog();
        }

        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUsername, "Cannot be blank!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUsername, "");
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Cannot be blank!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
