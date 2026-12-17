using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsPerson
    {
        public enum enMode { AddNew, Update};
        public enMode Mode = enMode.AddNew;
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }

        public string FullName
        {
            get
            {
                return $"{FirstName} {SecondName} {ThirdName} {LastName}";
            }
        }
        public DateTime Birthdate { get; set; }
        public byte Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public int NationalityCountryID { get; set; }
        public clsCountry CountryInfo { get; set; }
        public string ImagePath { get; set; }

        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = string.Empty;
            this.SecondName = string.Empty;
            this.ThirdName = string.Empty;
            this.LastName = string.Empty;
            this.Birthdate = DateTime.Now;
            this.Gender = 0;
            this.Phone = string.Empty;
            this.Email = string.Empty;
            this.Address = string.Empty;
            this.NationalityCountryID = -1;
            this.ImagePath = string.Empty;

            Mode = enMode.AddNew;
        }


        /*
        *  this private constructor prevent developer to access it from outside this class
           because it cant be used to create an object if you
           don't have the id and id is auto number in db. 
           you can access it through find method when you look for a 
           particular id in db and make an object if this id is found
        */
        private clsPerson(int PersonID, string FirstName, string SecondName, string ThirdName, string LastName,
                          DateTime Birthdate, byte Gender, string Phone, string Email, string Address, 
                          int NationalityCountryID, string ImagePath)
        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.Birthdate = Birthdate;
            this.Gender = Gender;
            this.Phone = Phone;
            this.Email = Email;
            this.Address = Address;
            this.NationalityCountryID = NationalityCountryID;
            this.CountryInfo = clsCountry.Find(NationalityCountryID);
            this.ImagePath = ImagePath;

            Mode = enMode.Update;
        }

        private bool _AddNewPerson()
        {
            //this function add a new person in db then return the id of the new person from db
            //it take all parameters except id because id it's auto number

            this.PersonID = clsPersonData.AddNewPerson(this.FirstName, this.SecondName, this.ThirdName, this.LastName, 
                this.Birthdate, this.Gender, this.Phone, this.Email, this.Address, this.NationalityCountryID, this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.FirstName, this.SecondName, this.ThirdName, this.LastName, 
                this.Birthdate, this.Gender, this.Phone, this.Email, this.Address, this.NationalityCountryID, this.ImagePath);
        }

        public static clsPerson Find(int PersonID)
        {
            bool IsFound = false;

            string FirstName = string.Empty, SecondName = string.Empty, ThirdName = string.Empty,
                LastName = string.Empty, Phone = string.Empty, Email = string.Empty, Address = string.Empty,
                ImagePath = string.Empty;

            DateTime Birthdate = DateTime.Now;
            byte Gender = 0;
            int NationalityCountryID = -1;

            IsFound = clsPersonData.GetPersonInfoByID(PersonID, ref FirstName, ref SecondName, ref ThirdName,
                ref LastName, ref Birthdate, ref Gender, ref Phone, ref Email, ref Address, ref NationalityCountryID,
                ref ImagePath);

            if (IsFound)
                return new clsPerson(PersonID, FirstName, SecondName, ThirdName, LastName, Birthdate, Gender, Phone,
                    Email, Address, NationalityCountryID, ImagePath);
            else
                return null;
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }

        public static bool IsPersonExist(int PersonID)
        {
            return clsPersonData.IsPersonExist(PersonID);
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewPerson())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdatePerson();
            }
            return false;
        }

    }
}
