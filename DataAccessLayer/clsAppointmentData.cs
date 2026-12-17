using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsAppointmentData
    {
        public static bool GetAppointmentInfoByID(int AppointmentID , ref int PatientID, ref int DoctorID, 
            ref DateTime AppointmentDateTime, ref byte AppointmentStatus, ref int MedicalRecordID, ref int PaymentID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Appointments Where AppointmentID = @AppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@AppointmentID", AppointmentID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    PatientID = (int)Reader["PatientID"];
                    DoctorID = (int)Reader["DoctorID"];
                    AppointmentDateTime = (DateTime)Reader["AppointmentDateTime"];
                    AppointmentStatus = (byte)Reader["AppointmentStatus"];

                    MedicalRecordID = Reader["MedicalRecordID"] != DBNull.Value ?
                        (int)Reader["MedicalRecordID"] : -1;

                    PaymentID = Reader["PaymentID"] != DBNull.Value ?
                        (int)Reader["PaymentID"] : -1;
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

        public static bool GetAppointmentInfoByPatientID(ref int AppointmentID, int PatientID, ref int DoctorID,
            ref DateTime AppointmentDateTime, ref byte AppointmentStatus, ref int MedicalRecordID, ref int PaymentID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Appointments PatientID = @PatientID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PatientID", PatientID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    AppointmentID = (int)Reader["AppointmentID"];
                    DoctorID = (int)Reader["DoctorID"];
                    AppointmentDateTime = (DateTime)Reader["AppointmentDateTime"];
                    AppointmentStatus = (byte)Reader["AppointmentStatus"];

                    MedicalRecordID = Reader["MedicalRecordID"] != DBNull.Value ?
                        (int)Reader["MedicalRecordID"] : -1;

                    PaymentID = Reader["PaymentID"] != DBNull.Value ?
                        (int)Reader["PaymentID"] : -1;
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

        public static bool GetAppointmentInfoByDoctorID(ref int AppointmentID, ref int PatientID, int DoctorID,
            ref DateTime AppointmentDateTime, ref byte AppointmentStatus, ref int MedicalRecordID, ref int PaymentID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Appointments Where DoctorID = @DoctorID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DoctorID", DoctorID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    AppointmentID = (int)Reader["AppointmentID"];
                    PatientID = (int)Reader["PatientID"];
                    AppointmentDateTime = (DateTime)Reader["AppointmentDateTime"];
                    AppointmentStatus = (byte)Reader["AppointmentStatus"];

                    MedicalRecordID = Reader["MedicalRecordID"] != DBNull.Value ?
                        (int)Reader["MedicalRecordID"] : -1;

                    PaymentID = Reader["PaymentID"] != DBNull.Value ?
                        (int)Reader["PaymentID"] : -1;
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
       
        public static int AddNewAppointment(int PatientID, int DoctorID, DateTime AppointmentDateTime, 
            byte AppointmentStatus, int MedicalRecordID, int PaymentID)
        {
            int AppointmentID = -1;


            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO Appointments (PatientID, DoctorID, AppointmentDateTime, AppointmentStatus, MedicalRecordID, PaymentID)
                                         Values (@PatientID, @DoctorID, @AppointmentDateTime, @AppointmentStatus, @MedicalRecordID, @PaymentID)
                             
                             Select SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PatientID", PatientID);
            Command.Parameters.AddWithValue("@DoctorID", DoctorID);
            Command.Parameters.AddWithValue("@AppointmentDateTime", AppointmentDateTime);
            Command.Parameters.AddWithValue("@AppointmentStatus", AppointmentStatus);

            if(MedicalRecordID != -1)
                Command.Parameters.AddWithValue("@MedicalRecordID", MedicalRecordID);
            else
                Command.Parameters.AddWithValue("@MedicalRecordID", DBNull.Value);

            if(PaymentID != -1)
                Command.Parameters.AddWithValue("@PaymentID", PaymentID);
            else
                Command.Parameters.AddWithValue("@PaymentID", DBNull.Value);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    AppointmentID = InsertedID;
                }
            }
            catch (Exception ex)
            {
                AppointmentID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return AppointmentID;
        }

        public static bool UpdateAppointment(int AppointmentID, int PatientID, int DoctorID, DateTime AppointmentDateTime,
            byte AppointmentStatus, int MedicalRecordID, int PaymentID)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Update Appointments
                             set PatientID = @PatientID,
                                 DoctorID = @DoctorID,
                                 AppointmentDateTime = @AppointmentDateTime,
                                 AppointmentStatus = @AppointmentStatus,
                                 MedicalRecordID = @MedicalRecordID,
                                 PaymentID = @PaymentID
                             Where AppointmentID = @AppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@AppointmentID", AppointmentID);
            Command.Parameters.AddWithValue("@PatientID", PatientID);
            Command.Parameters.AddWithValue("@DoctorID", DoctorID);
            Command.Parameters.AddWithValue("@AppointmentDateTime", AppointmentDateTime);

            Command.Parameters.AddWithValue("@AppointmentStatus", AppointmentStatus);

            if (MedicalRecordID != -1)
                Command.Parameters.AddWithValue("@MedicalRecordID", MedicalRecordID);
            else
                Command.Parameters.AddWithValue("@MedicalRecordID", DBNull.Value);

            if (PaymentID != -1)
                Command.Parameters.AddWithValue("@PaymentID", PaymentID);
            else
                Command.Parameters.AddWithValue("@PaymentID", DBNull.Value);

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


        public static bool DeleteAppointment(int AppointmentID)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Delete from Appointments where AppointmentID = @AppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@AppointmentID", AppointmentID);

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

        public static bool IsAppointmentExist(int AppointmentID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select Found = 1 from Appointments where AppointmentID = @AppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@AppointmentID", AppointmentID);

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

        public static bool DoesPatientHaveAppointment(int PatientID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select Found = 1 from Appointments where PatientID = @PatientID";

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

        public static bool DoesDoctorHaveAppointment(int DoctorID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select Found = 1 from Appointments where DoctorID = @DoctorID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DoctorID", DoctorID);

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


        public static bool IsDoctorBusy(int DoctorID, DateTime AppointmentDateTime)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"SELECT 1
                                FROM Appointments
                                WHERE AppointmentDateTime = @AppointmentDateTime
                                AND DoctorID = @DoctorID
                                AND AppointmentStatus IN (1, 2)";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DoctorID", DoctorID);
            Command.Parameters.AddWithValue("@AppointmentDateTime", AppointmentDateTime);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                IsFound = Reader.HasRows;

                Reader.Close();
            }
            catch(Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool UpdateStatus(int AppointmentID, byte NewStatus)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"update Appointments
                             set AppointmentStatus = @NewStatus
                             where AppointmentID = @AppointmentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@AppointmentID", AppointmentID);
            Command.Parameters.AddWithValue("@NewStatus", NewStatus);


            try
            {
                Connection.Open();

                RowsAffected = Command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                //return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected > 0;
        }

        public static bool UpdateNoShowAppointments(byte NoShowStatus, byte PendingStatus, byte ConfirmedStatus)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"UPDATE Appointments SET AppointmentStatus = @NoShowStatus
                                WHERE AppointmentDateTime < DATEADD(MINUTE, -15, GETDATE())
                                AND AppointmentStatus IN (@PendingStatus, @ConfirmedStatus);";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PendingStatus", PendingStatus);
            Command.Parameters.AddWithValue("@ConfirmedStatus", ConfirmedStatus);
            Command.Parameters.AddWithValue("@NoShowStatus", NoShowStatus);


            try
            {
                Connection.Open();

                RowsAffected = Command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                //return false;
            }
            finally
            {
                Connection.Close();
            }

            return RowsAffected > 0;
        }

        public static DataTable GetAllAppointments()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Appointments_View";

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

        public static DataTable GetAllTodayAppointments()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from vwTodayAppointments";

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

        public static DataTable GetAllPatientAppointments(int PatientID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Appointments_View Where PatientID = @PatientID";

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


        public static DataTable GetAllDoctorAppointments(int DoctorID)
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Appointments_View Where DoctorID = @DoctorID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DoctorID", DoctorID);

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
