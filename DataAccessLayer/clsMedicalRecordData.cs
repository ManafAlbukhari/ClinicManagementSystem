using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsMedicalRecordData
    {
        public static bool GetMedicalRecordInfoByID(int MedicalRecordID, ref string VisitDescription, ref string Diagnosis,
            ref string AdditionalNotes)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from MedicalRecords where MedicalRecordID = @MedicalRecordID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@MedicalRecordID", MedicalRecordID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    VisitDescription = Reader["VisitDescription"] != DBNull.Value ?
                        (string)Reader["VisitDescription"] : "";

                    Diagnosis = Reader["Diagnosis"] != DBNull.Value ?
                        (string)Reader["Diagnosis"] : "";

                    AdditionalNotes = Reader["AdditionalNotes"] != DBNull.Value ?
                        (string)Reader["AdditionalNotes"] : "";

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

        public static int AddNewMedicalRecord(string VisitDescription, string Diagnosis,
            string AdditionalNotes)
        {
            int MedicalRecordID = -1;


            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO MedicalRecords (VisitDescription, Diagnosis, AdditionalNotes)
                                         Values (@VisitDescription, @Diagnosis, @AdditionalNotes)
                             
                             Select SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            if(VisitDescription != "")
                Command.Parameters.AddWithValue("@VisitDescription", VisitDescription);
            else
                Command.Parameters.AddWithValue("@VisitDescription", DBNull.Value);

            if(Diagnosis != "")
                Command.Parameters.AddWithValue("@Diagnosis", Diagnosis);
            else
                Command.Parameters.AddWithValue("@Diagnosis", DBNull.Value);

            if(AdditionalNotes != "")
                Command.Parameters.AddWithValue("@AdditionalNotes", AdditionalNotes);
            else
                Command.Parameters.AddWithValue("@AdditionalNotes", DBNull.Value);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    MedicalRecordID = InsertedID;
                }
            }
            catch (Exception ex)
            {
                MedicalRecordID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return MedicalRecordID;
        }

        public static bool UpdateMedicalRecord(int MedicalRecordID, string VisitDescription, string Diagnosis,
            string AdditionalNotes)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Update MedicalRecords
                             set VisitDescription = @VisitDescription,
                                 Diagnosis = @Diagnosis,
                                 AdditionalNotes = @AdditionalNotes
                             Where MedicalRecordID = @MedicalRecordID";

            SqlCommand Command = new SqlCommand(Query, Connection);


            if (VisitDescription != "")
                Command.Parameters.AddWithValue("@VisitDescription", VisitDescription);
            else
                Command.Parameters.AddWithValue("@VisitDescription", DBNull.Value);

            if (Diagnosis != "")
                Command.Parameters.AddWithValue("@Diagnosis", Diagnosis);
            else
                Command.Parameters.AddWithValue("@Diagnosis", DBNull.Value);

            if(AdditionalNotes != "")
                Command.Parameters.AddWithValue("@AdditionalNotes", AdditionalNotes);
            else
                Command.Parameters.AddWithValue("@AdditionalNotes", DBNull.Value);

            try
            {
                Connection.Open();

                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return (RowsAffected > 0);
        }

        public static bool DeleteMedicalRecord(int MedicalRecordID)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Delete from MedicalRecords where MedicalRecordID = @MedicalRecordID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@MedicalRecordID", MedicalRecordID);

            try
            {
                Connection.Open();

                RowsAffected = Command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Connection.Close();
            }

            return (RowsAffected > 0);
        }

        public static bool IsMedicalRecordExist(int MedicalRecordID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select Found = 1 from MedicalRecords where MedicalRecordID = @MedicalRecordID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@MedicalRecordID", MedicalRecordID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                IsFound = Reader.HasRows;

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

        public static DataTable GetAllMedicalRecords()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from MedicalRecords";

            SqlCommand Command = new SqlCommand(Query, Connection);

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

        public static DataTable GetAllPatientMedicalRecords(int PatientID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from PatientMedicalRecords_View Where PatientID = @PatientID";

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

        public static bool DoesPatientHaveMedicalRecord(int PatientID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select found = 1 from PatientMedicalRecords_View where PatientID = @PatientID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PatientID", PatientID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                IsFound = Reader.HasRows;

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

    }
}
