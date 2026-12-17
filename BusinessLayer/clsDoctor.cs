using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsDoctor
    {
        public enum enMode { AddNew, Update};
        public enMode Mode = enMode.AddNew;
        public int DoctorID { get; set; }
        public int PersonID { get; set; }
        public clsPerson PersonInfo;
        public string Specialization { get; set; }

        public clsDoctor() 
        {
            this.DoctorID = -1;
            this.Specialization = "";

            Mode = enMode.AddNew;
        }

        private clsDoctor(int DoctorID, int PersonID, string Specialization)
        {
            this.DoctorID = DoctorID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(this.PersonID);
            this.Specialization = Specialization;

            Mode = enMode.Update;
        }

        private bool _AddNewDoctor()
        {
            this.DoctorID = (clsDoctorData.AddNewDoctor(this.PersonID, this.Specialization));

            return (this.DoctorID != -1);
        }

        private bool _UpdateDoctor()
        {
            return clsDoctorData.UpdateDoctor(this.DoctorID, this.PersonID, this.Specialization);
        }

        public static clsDoctor Find(int DoctorID)
        {
            int PersonID = -1;
            string Specialization = "";

            if (clsDoctorData.GetDoctorInfoByID(DoctorID, ref PersonID, ref Specialization))
                return new clsDoctor(DoctorID, PersonID, Specialization);
            else
                return null;
        }

        public static bool DeleteDoctor(int DoctorID)
        {
            return clsDoctorData.DeleteDoctor(DoctorID);
        }

        public static bool IsDoctorExist(int DoctorID)
        {
            return clsDoctorData.IsDoctorExist(DoctorID);
        }

        public static DataTable GetAllDoctors()
        {
            return clsDoctorData.GetAllDoctors();
        }

        public bool Save()
        {
            //this.PersonInfo.Mode = (clsPerson.enMode)Mode;

            //if (!this.PersonInfo.Save())
            //    return false;

            //this.PersonID = this.PersonInfo.PersonID;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDoctor())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateDoctor();
            }

            return false;
        }
    }
}
