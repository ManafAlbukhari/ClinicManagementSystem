using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsPatient
    {
        public enum enMode { AddNew, Update};
        public enMode Mode = enMode.AddNew;
        public int PatientID {  get; set; }
        public int PersonID { get; set; }
        public clsPerson PersonInfo;

        public clsPatient()
        {
            this.PatientID = -1;

            Mode = enMode.AddNew;
        }

        private clsPatient(int PatientID, int PersonID)
        {
            this.PatientID = PatientID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);

            Mode = enMode.Update;
        }

        private bool _AddNewPatient()
        {
            this.PatientID = (clsPatientData.AddNewPatient(this.PersonID));

            return (this.PatientID != -1);
        }

        private bool _UpdatePatient()
        {
            return clsPatientData.UpdatePatient(this.PatientID, this.PersonID);
        }

        public static clsPatient Find(int PatientID)
        {
            int PersonID = -1;

            if (clsPatientData.GetPatientInfoByID(PatientID, ref PersonID))
                return new clsPatient(PatientID, PersonID);
            else
                return null;
        }

       

        public static bool DeletePatient(int PatientID)
        {
            return clsPatientData.DeletePatient(PatientID);
        }

        public static bool IsPatientExist(int PatientID)
        {
            return clsPatientData.IsPatientExist(PatientID);
        }

        public static DataTable GetAllPatients()
        {
            return clsPatientData.GetAllPatients();
        }

        public bool Save()
        {
            //this.PersonInfo.Mode = (clsPerson.enMode)Mode;

            //if (!this.PersonInfo.Save())
            //    return false;

            //this.PersonID = this.PersonInfo.PersonID;

            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewPatient())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdatePatient();
            }

            return false;
        }
    }
}
