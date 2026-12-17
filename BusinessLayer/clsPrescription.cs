using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsPrescription
    {
        public int PrescriptionID { get; set; }
        public int MedicalRecordID { get; set; }

        public clsMedicalRecord MedicalRecordInfo;
        public string MedicationName { get; set; }
        public string Dosage {  get; set; }
        public string Frequency { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string SpecialInstructions { get; set; }

        public clsPrescription()
        {
            this.PrescriptionID = -1;
            this.MedicalRecordID = -1;
            this.MedicationName = "";
            this.Dosage = "";
            this.Frequency = "";
            this.StartDate = DateTime.Now;
            this.EndDate = DateTime.Now;
            this.SpecialInstructions = "";
        }

        private clsPrescription(int PrescriptionID, int MedicalRecordID, string MedicationName, string Dosage, string Frequency,
                                DateTime StartDate, DateTime EndDate, string SpecialInstructions)
        {
            this.PrescriptionID = PrescriptionID;
            this.MedicalRecordID = MedicalRecordID;
            this.MedicationName = MedicationName;
            this.Dosage = Dosage;
            this.Frequency = Frequency;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.SpecialInstructions = SpecialInstructions;
        }

        private bool _AddNewPrescription()
        {
            PrescriptionID = (clsPrescriptionData.AddNewPrescription(MedicalRecordID, MedicationName, Dosage, Frequency,
                StartDate, EndDate, SpecialInstructions));

            return (PrescriptionID != -1);
        }

        public static clsPrescription Find(int PrescriptionID)
        {
            bool IsFound = false;

            int MedicalRecordID = -1;
            string MedicationName = "", Dosage = "", Frequency = "", SpecialInstructions = "";
            DateTime StartDate = DateTime.Now, EndDate = DateTime.Now;

            IsFound = (clsPrescriptionData.GetPrescriptionInfoByID(PrescriptionID, ref MedicalRecordID, ref MedicationName,
                ref Dosage, ref Frequency, ref StartDate, ref EndDate, ref SpecialInstructions));

            if (IsFound)
            {
                return new clsPrescription(PrescriptionID, MedicalRecordID, MedicationName, Dosage, Frequency,
                    StartDate, EndDate, SpecialInstructions);
            }
            else
                return null;
        }

        public static DataTable GetAllPatientPrescriptions(int PatientID)
        {
            return clsPrescriptionData.GetAllPatientPrescriptions(PatientID);
        }


        public bool Save()
        {
            if (_AddNewPrescription())
                return true;

            return false;
        }
    }
}
