using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsPayment
    {
        public enum enMode { AddNew, Update };
        public enMode Mode = enMode.AddNew;
        public int PaymentID { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public float AmountPaid { get; set; }
        public string AdditionalNotes { get; set; }

        public clsPayment()
        {
            this.PaymentID = -1;
            this.PaymentDate = DateTime.Now;
            this.PaymentMethod = string.Empty;
            this.AmountPaid = 0;
            this.AdditionalNotes = string.Empty;

            Mode = enMode.AddNew;
        }

        private clsPayment(int PaymentID, DateTime PaymentDate, string PaymentMethod, float AmountPaid, string AdditionalNotes)
        {
            this.PaymentID = PaymentID;
            this.PaymentDate = PaymentDate;
            this.PaymentMethod = PaymentMethod;
            this.AmountPaid = AmountPaid;
            this.AdditionalNotes = AdditionalNotes;


            Mode = enMode.Update;
        }

        private bool _AddNewPayment()
        {
            this.PaymentID = (clsPaymentData.AddNewPayment(PaymentDate, PaymentMethod, AmountPaid, AdditionalNotes));

            return (this.PaymentID != -1);
        }

        private bool _UpdatePayment()
        {
            return clsPaymentData.UpdatePayment(PaymentID, PaymentDate, PaymentMethod, AmountPaid, AdditionalNotes);
        }

        public static clsPayment Find(int PaymentID)
        {
            DateTime PaymentDate = DateTime.Now;
            string PaymentMethod = "", AdditionalNotes = "";
            float AmountPaid = 0;

            if (clsPaymentData.GetPaymentInfoByID(PaymentID, ref PaymentDate, ref PaymentMethod, ref AmountPaid, ref AdditionalNotes))
                return new clsPayment(PaymentID, PaymentDate, PaymentMethod, AmountPaid, AdditionalNotes);
            else
                return null;
        }

        public static bool DeletePayment(int PaymentID)
        {
            return clsPaymentData.DeletePayment(PaymentID);
        }

        public static DataTable GetAllPayments()
        {
            return clsPaymentData.GetAllPayments();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPayment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdatePayment();
            }
            return false;
        }
    }
}
