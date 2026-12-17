using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsAppointment
    {
        public enum enMode { AddNew, Update};
        public enMode Mode = enMode.AddNew;

        public enum enAppointmentStatus { Pending = 1, Confirmed = 2, Completed = 3, Cancelled = 4, NoShow = 5};

        public int AppointmentID {  get; set; }
        public int PatientID { get; set; }
        public clsPatient PatientInfo;
        public int DoctorID { get; set; }
        public clsDoctor DoctorInfo;
        public DateTime AppointmentDateTime { get; set; }
        public enAppointmentStatus AppointmentStatus { get; set; }
        public string StatusText
        {
            get
            {
                switch (AppointmentStatus)
                {
                    case enAppointmentStatus.Pending:
                        return "Pending";
                    case enAppointmentStatus.Confirmed:
                        return "Confirmed";
                    case enAppointmentStatus.Completed:
                        return "Completed";
                    case enAppointmentStatus.Cancelled:
                        return "Cancelled";
                    case enAppointmentStatus.NoShow:
                        return "No Show";
                    default:
                        return "Unknown";
                }
            }
        }

        public int MedicalRecordID { get; set; }
        public clsMedicalRecord MedicalRecordInfo;

        public int PaymentID { get; set; }
        public clsPayment PaymentInfo;

        public clsAppointment()
        {
            this.AppointmentID = -1;
            this.PatientID = -1;
            this.DoctorID = -1;
            this.AppointmentDateTime = DateTime.Now;
            this.AppointmentStatus = enAppointmentStatus.Pending;
            this.MedicalRecordID = -1;
            this.PaymentID = -1;

            Mode = enMode.AddNew;
        }

        private clsAppointment(int AppointmentID, int PatientID, int DoctorID, DateTime AppointmentDateTime, 
            enAppointmentStatus AppointmentStatus, int MedicalRecordID, int PaymentID)
        {
            this.AppointmentID = AppointmentID;
            this.PatientID = PatientID;
            this.PatientInfo = clsPatient.Find(PatientID);
            this.DoctorID = DoctorID;
            this.DoctorInfo = clsDoctor.Find(DoctorID);
            this.AppointmentDateTime = AppointmentDateTime;
            this.AppointmentStatus = AppointmentStatus;
            this.MedicalRecordID = MedicalRecordID;
            this.MedicalRecordInfo = clsMedicalRecord.Find(MedicalRecordID);
            this.PaymentID = PaymentID;
            this.PaymentInfo = clsPayment.Find(PaymentID);

            Mode = enMode.Update;
        }

        private bool _AddNewAppointment()
        {
            this.AppointmentID = (clsAppointmentData.AddNewAppointment(PatientID, DoctorID, AppointmentDateTime, 
                (byte)AppointmentStatus, MedicalRecordID, PaymentID));

            return (this.AppointmentID != -1);
        }

        private bool _UpdateAppointment()
        {
            return clsAppointmentData.UpdateAppointment(AppointmentID, PatientID, DoctorID, AppointmentDateTime, 
                (byte)AppointmentStatus, MedicalRecordID, PaymentID);
        }

        public static clsAppointment FindByAppointmentID(int AppointmentID)
        {
            bool IsFound = false;

           int PatientID = -1, DoctorID = -1, MedicalRecordID = -1, PaymentID = -1;
            DateTime AppointmentDateTime = DateTime.Now;
            byte AppointmentStatus = 0;

            IsFound = clsAppointmentData.GetAppointmentInfoByID(AppointmentID, ref PatientID, ref DoctorID,
                ref AppointmentDateTime, ref AppointmentStatus, ref MedicalRecordID, ref PaymentID);

            if (IsFound)
                return new clsAppointment(AppointmentID, PatientID, DoctorID, AppointmentDateTime,
                    (enAppointmentStatus)AppointmentStatus, MedicalRecordID, PaymentID);
            else
                return null;
        }

        public static clsAppointment FindByPatientID(int PatientID)
        {
            bool IsFound = false;

            int AppointmentID = -1, DoctorID = -1, MedicalRecordID = -1, PaymentID = -1;
            DateTime AppointmentDateTime = DateTime.Now;
            byte AppointmentStatus = 0;

            IsFound = clsAppointmentData.GetAppointmentInfoByPatientID(ref AppointmentID, PatientID, ref DoctorID,
                ref AppointmentDateTime, ref AppointmentStatus, ref MedicalRecordID, ref PaymentID);

            if (IsFound)
                return new clsAppointment(AppointmentID, PatientID, DoctorID, AppointmentDateTime,
                    (enAppointmentStatus)AppointmentStatus, MedicalRecordID, PaymentID);
            else
                return null;
        }

        public static clsAppointment FindByDoctorID(int DoctorID)
        {
            bool IsFound = false;

            int AppointmentID = -1, PatientID = -1, MedicalRecordID = -1, PaymentID = -1;
            DateTime AppointmentDateTime = DateTime.Now;
            byte AppointmentStatus = 0;

            IsFound = clsAppointmentData.GetAppointmentInfoByDoctorID(ref AppointmentID, ref PatientID, DoctorID,
                ref AppointmentDateTime, ref AppointmentStatus, ref MedicalRecordID, ref PaymentID);

            if (IsFound)
                return new clsAppointment(AppointmentID, PatientID, DoctorID, AppointmentDateTime,
                    (enAppointmentStatus)AppointmentStatus, MedicalRecordID, PaymentID);
            else
                return null;
        }

        public static bool DeleteAppointment(int AppointmentID)
        {
            return clsAppointmentData.DeleteAppointment(AppointmentID);
        }

        public static bool DoesPatientHaveAppointment(int PatientID)
        {
            return clsAppointmentData.DoesPatientHaveAppointment(PatientID);
        }

        public static bool DoesDoctorHaveAppointment(int DoctorID)
        {
            return clsAppointmentData.DoesDoctorHaveAppointment(DoctorID);
        }

        public static DataTable GetAllAppointments()
        {
            return clsAppointmentData.GetAllAppointments();
        }

        public static DataTable GetAllTodayAppointments()
        {
            return clsAppointmentData.GetAllTodayAppointments();
        }

        public static DataTable GetAllPatientAppointments(int PatientID)
        {
            return clsAppointmentData.GetAllPatientAppointments(PatientID);
        }

        public static DataTable GetAllDoctorAppointments(int DoctorID)
        {
            return clsAppointmentData.GetAllDoctorAppointments(DoctorID);
        }

        public static bool IsDoctorBusy(int DoctorID, DateTime AppointmentDateTime)
        {
            return clsAppointmentData.IsDoctorBusy(DoctorID, AppointmentDateTime);
        }

        public bool IsPaymentExist()
        {
            return (PaymentID != -1);
        }

        public bool IsAppointmentConfirmed()
        {
            return (AppointmentStatus == enAppointmentStatus.Confirmed);
        }

        public bool Cancel()
        {
            return clsAppointmentData.UpdateStatus(AppointmentID, (byte)enAppointmentStatus.Cancelled);
        }

        public bool IsAppointmentCancelled()
        {
            return (AppointmentStatus == enAppointmentStatus.Cancelled);
        }

        public bool Confirm()
        {
            return clsAppointmentData.UpdateStatus(AppointmentID, (byte)enAppointmentStatus.Confirmed);
        }

        public bool Complete()
        {
            if (AppointmentDateTime > DateTime.Now)
                return false;

            return clsAppointmentData.UpdateStatus(AppointmentID, (byte)enAppointmentStatus.Completed);
        }

        public static bool NoShow(int AppointmentID, enAppointmentStatus Status)
        {
            return clsAppointmentData.UpdateStatus(AppointmentID, (byte) Status);

        }

        public static bool UpdateNoShowAppointments()
        {
            return clsAppointmentData.UpdateNoShowAppointments((byte)enAppointmentStatus.NoShow, 
                (byte)enAppointmentStatus.Pending, (byte)enAppointmentStatus.Confirmed);
        } 

        public bool DoesAppointmentHaveMedical()
        {
            return (MedicalRecordID != -1);
        }

        public bool IsAppointmentCompleted()
        {
            return (AppointmentStatus == enAppointmentStatus.Completed);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewAppointment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateAppointment();
            }
            return false;
        }

    }
}
