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

namespace ClinicManagementSystem.Payments
{
    public partial class frmAddPayment : Form
    {
        private int _AppointmentID = -1;
        private clsAppointment _Appointment;

        private clsPayment _Payment;

        public frmAddPayment(int AppointmentID)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
        }

        private void _ResetDefaultValues()
        {
            _Payment = new clsPayment();
            this.Text = "Add New Payment";
            lblTitle.Text = this.Text;

            rbCash.Checked = true;
            dtpPaymentDate.Value = DateTime.Now;
            txtAmountPaid.Text = "";
            txtAdditionalNotes.Text = "";
        }

        private void frmMakePayment_Load(object sender, EventArgs e)
        {
            ctrlAppointmentCard1.LoadAppointmenInfo(_AppointmentID);
            _Appointment = ctrlAppointmentCard1.SelectedAppointmentInfo;

            _ResetDefaultValues();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Payment.PaymentDate = dtpPaymentDate.Value;
            _Payment.PaymentMethod = rbCash.Checked == true ? "Cash" : "Card";
            _Payment.AmountPaid = Convert.ToSingle(txtAmountPaid.Text.Trim());
            _Payment.AdditionalNotes = txtAdditionalNotes.Text.Trim();

            if (_Payment.Save())
            {
                lblPaymentID.Text = _Payment.PaymentID.ToString();

                _Appointment.AppointmentStatus = clsAppointment.enAppointmentStatus.Confirmed;
                _Appointment.PaymentID = _Payment.PaymentID;

                if (_Appointment.Save())
                {
                    ctrlAppointmentCard1.AppointmentStatus = _Appointment.StatusText;
                }

                MessageBox.Show("Payment processed Successfully.", "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
                MessageBox.Show("Error: Payment processed Faild.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

    }
}
