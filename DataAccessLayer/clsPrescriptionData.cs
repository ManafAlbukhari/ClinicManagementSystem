using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsPrescriptionData
    {
        public static bool GetPrescriptionInfoByID(int PrescriptionID, ref int MedicalRecordID, ref string MedicationName,
           ref string Dosage, ref string Frequency, ref DateTime StartDate, ref DateTime EndDate, ref string SpecialInstructions)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Prescriptions where PrescriptionID = @PrescriptionID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PrescriptionID", PrescriptionID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    MedicalRecordID = (int)Reader["MedicalRecordID"];
                    MedicationName = (string)Reader["MedicationName"];
                    Dosage = (string)Reader["Dosage"];
                    Frequency = (string)Reader["Frequency"];
                    StartDate = (DateTime)Reader["StartDate"];
                    EndDate = (DateTime)Reader["EndDate"];

                    SpecialInstructions = Reader["SpecialInstructions"] != DBNull.Value ?
                        (string)Reader["SpecialInstructions"] : "";
                }
                else
                    IsFound = false;

                Reader.Close();
            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static int AddNewPrescription(int MedicalRecordID, string MedicationName, string Dosage, string Frequency, 
            DateTime StartDate, DateTime EndDate, string SpecialInstructions)
        {
            int PrescriptionID = -1;


            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO Prescriptions (MedicalRecordID, MedicationName, Dosage, Frequency, StartDate, EndDate,
                                                        SpecialInstructions)
                                         Values (@MedicalRecordID, @MedicationName, @Dosage, @Frequency, @StartDate, @EndDate,
                                                 @SpecialInstructions)
                             
                             Select SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@MedicalRecordID", MedicalRecordID);
            Command.Parameters.AddWithValue("@MedicationName", MedicationName);
            Command.Parameters.AddWithValue("@Dosage", Dosage);
            Command.Parameters.AddWithValue("@Frequency", Frequency);
            Command.Parameters.AddWithValue("@StartDate", StartDate);
            Command.Parameters.AddWithValue("@EndDate", EndDate);

            if(SpecialInstructions != "")
                Command.Parameters.AddWithValue("@SpecialInstructions", SpecialInstructions);
            else
                Command.Parameters.AddWithValue("@SpecialInstructions", DBNull.Value);


            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    PrescriptionID = InsertedID;
                }
            }
            catch (Exception ex)
            {
                PrescriptionID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return PrescriptionID;
        }


        public static DataTable GetAllPatientPrescriptions(int PatientID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT P.*
                             FROM Prescriptions P
                             INNER JOIN Appointments V
                             ON P.MedicalRecordID = V.MedicalRecordID
                             WHERE V.PatientID = @PatientID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PatientID", PatientID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.HasRows)
                    dt.Load(Reader);

                Reader.Close();
            }
            catch (Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }

    }
}
