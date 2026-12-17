using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsPaymentData
    {
        public static bool GetPaymentInfoByID(int PaymentID, ref DateTime PaymentDate, ref string PaymentMethod,
           ref float AmountPaid, ref string AdditionalNotes)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Payments where PaymentID = @PaymentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PaymentID", PaymentID);

            try
            {
                Connection.Open();

                SqlDataReader Reader = Command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    PaymentDate = (DateTime)Reader["PaymentDate"];

                    PaymentMethod = Reader["PaymentMethod"] != DBNull.Value ?
                        (string)Reader["PaymentMethod"] : "";

                    AmountPaid = (float)Reader["AmountPaid"];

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

        public static int AddNewPayment(DateTime PaymentDate, string PaymentMethod,
           float AmountPaid, string AdditionalNotes)
        {
            int PaymentID = -1;


            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO Payments (PaymentDate, PaymentMethod, AmountPaid, AdditionalNotes)
                                         Values (@PaymentDate, @PaymentMethod, @AmountPaid, @AdditionalNotes)
                             
                             Select SCOPE_IDENTITY();";

            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("@PaymentDate", PaymentDate);

            if (PaymentMethod != "")
                Command.Parameters.AddWithValue("@PaymentMethod", PaymentMethod);
            else
                Command.Parameters.AddWithValue("@PaymentMethod", DBNull.Value);


            Command.Parameters.AddWithValue("@AmountPaid", AmountPaid);

            if (AdditionalNotes != "")
                Command.Parameters.AddWithValue("@AdditionalNotes", AdditionalNotes);
            else
                Command.Parameters.AddWithValue("@AdditionalNotes", DBNull.Value);

            try
            {
                Connection.Open();

                object Result = Command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    PaymentID = InsertedID;
                }
            }
            catch (Exception ex)
            {
                PaymentID = -1;
            }
            finally
            {
                Connection.Close();
            }

            return PaymentID;
        }

        public static bool UpdatePayment(int PaymentID, DateTime PaymentDate, string PaymentMethod,
           float AmountPaid, string AdditionalNotes)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Update Payments
                             set PaymentDate = @PaymentDate,
                                 PaymentMethod = @PaymentMethod,
                                 AmountPaid = @AmountPaid,
                                 AdditionalNotes = @AdditionalNotes
                             Where PaymentID = @PaymentID";

            SqlCommand Command = new SqlCommand(Query, Connection);


            Command.Parameters.AddWithValue("@PaymentDate", PaymentDate);

            if (PaymentMethod != "")
                Command.Parameters.AddWithValue("@PaymentMethod", PaymentMethod);
            else
                Command.Parameters.AddWithValue("@PaymentMethod", DBNull.Value);


            Command.Parameters.AddWithValue("@AmountPaid", AmountPaid);

            if (AdditionalNotes != "")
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

        public static bool DeletePayment(int PaymentID)
        {
            int RowsAffected = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Delete from Payments where PaymentID = @PaymentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PaymentID", PaymentID);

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

        public static bool IsPaymentExist(int PaymentID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select Found = 1 from Payments where PaymentID = @PaymentID";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PaymentID", PaymentID);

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

        public static DataTable GetAllPayments()
        {
            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Payments";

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

    }
}
