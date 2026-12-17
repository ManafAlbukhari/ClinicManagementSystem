using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsMedicalRecord
    {
        public enum enMode { AddNew, Update};
        public enMode Mode = enMode.AddNew;
        public int MedicalRecordID {  get; set; }
        public string VisitDescription { get; set; }
        public string Diagnosis { get; set; }
        public string AdditionalNotes { get; set; }

        public clsMedicalRecord()
        {
            this.MedicalRecordID = -1;
            this.VisitDescription = string.Empty;
            this.Diagnosis = string.Empty;
            this.AdditionalNotes = string.Empty;

            Mode = enMode.AddNew;
        }

        private clsMedicalRecord(int MedicalRecordID, string VisitDescription, string Diagnosis, string AdditionalNotes)
        {
            this.MedicalRecordID = MedicalRecordID;
            this.VisitDescription = VisitDescription;
            this.Diagnosis = Diagnosis;
            this.AdditionalNotes = AdditionalNotes;

            Mode = enMode.Update;
        }

        private bool _AddNewMedicalRecord()
        {
            this.MedicalRecordID = (clsMedicalRecordData.AddNewMedicalRecord(VisitDescription, Diagnosis, AdditionalNotes));

            return (this.MedicalRecordID != -1);
        }

        private bool _UpdateMedicalRecord()
        {
            return clsMedicalRecordData.UpdateMedicalRecord(MedicalRecordID, VisitDescription, Diagnosis, AdditionalNotes);
        }

        public static clsMedicalRecord Find(int MedicalRecordID)
        {
            string VisitDescription = "", Diagnosis = "", AdditionalNotes = "";

            if (clsMedicalRecordData.GetMedicalRecordInfoByID(MedicalRecordID, ref VisitDescription, ref Diagnosis, ref AdditionalNotes))
                return new clsMedicalRecord(MedicalRecordID, VisitDescription, Diagnosis, AdditionalNotes);
            else
                return null;
        }

        public static bool DeleteMedicalRecord(int MedicalRecordID)
        {
            return clsMedicalRecordData.DeleteMedicalRecord(MedicalRecordID);
        }

        public static DataTable GetAllMedicalRecords()
        {
            return clsMedicalRecordData.GetAllMedicalRecords();
        }

        public static DataTable GetAllPatientMedicalRecords(int PatientID)
        {
            return clsMedicalRecordData.GetAllPatientMedicalRecords(PatientID);
        }

        public static bool DoesPatientHaveMedicalRecord(int PatientID)
        {
            return clsMedicalRecordData.DoesPatientHaveMedicalRecord(PatientID);
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewMedicalRecord())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateMedicalRecord();
            }
            return false;
        }

    }
}
