using Microsoft.Data.SqlClient;
using System;

namespace FlightManagement
{
    // Sample Data
    internal class Database
    {
        string connectionString =
            "Data Source=Your SQL Server Name;Initial Catalog=FlightManagementDB;"
            + "Integrated Security=true;TrustServerCertificate=True";

        public void AddSampleData()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string adminQuery =
                        "IF NOT EXISTS (SELECT * FROM Users WHERE Email = @Email) INSERT INTO Users (Name, Email, Password, Role) VALUES (@Name, @Email, @Password, @Role)";

                    SqlCommand adminCommand =
                        new SqlCommand(adminQuery, connection);

                    adminCommand.Parameters.AddWithValue("@Name", "Administrator");
                    adminCommand.Parameters.AddWithValue("@Email", "");              // Add Email and Password for admin.
                    adminCommand.Parameters.AddWithValue("@Password", "");
                    adminCommand.Parameters.AddWithValue("@Role", "Admin");

                    adminCommand.ExecuteNonQuery();

                    // Add sample flights only once
                    string checkQuery = "SELECT COUNT(*) FROM Flights";

                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);

                    int flightCount = (int)checkCommand.ExecuteScalar();

                    if (flightCount == 0)
                    {
                        string flightQuery =
                            "INSERT INTO Flights "
                            + "(Origin, Destination, FlightDate, FlightTime, Price, Status) "
                            + "VALUES (@Origin, @Destination, @Date, @Time, @Price, 'Active'); "
                            + "SELECT SCOPE_IDENTITY();";

                        AddFlight(connection, flightQuery,
                            "Calgary", "Toronto", new DateTime(2026, 12, 10),
                            new TimeSpan(9, 0, 0), 250);

                        AddFlight(connection, flightQuery,
                            "Calgary", "Vancouver", new DateTime(2026, 12, 12),
                            new TimeSpan(11, 0, 0), 180);

                        AddFlight(connection, flightQuery,
                            "Toronto", "Montreal", new DateTime(2026, 12, 15),
                            new TimeSpan(14, 0, 0), 150);

                        AddFlight(connection, flightQuery,
                            "Vancouver", "Calgary", new DateTime(2026, 12, 20),
                            new TimeSpan(16, 0, 0), 200);
                    }

                    Console.WriteLine("Sample data added successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        void AddFlight(SqlConnection connection, string query,
            string origin, string destination, DateTime date,
            TimeSpan time, decimal price)
        {
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Origin", origin);
            command.Parameters.AddWithValue("@Destination", destination);
            command.Parameters.AddWithValue("@Date", date);
            command.Parameters.AddWithValue("@Time", time);
            command.Parameters.AddWithValue("@Price", price);

            int flightID = Convert.ToInt32(command.ExecuteScalar());

            for (int i = 1; i <= 8; i++)
            {
                string seatNumber = "A" + i;

                string seatQuery =
                    "INSERT INTO Seats (FlightID, SeatNumber, IsBooked) "
                    + "VALUES (@FlightID, @SeatNumber, 0)";

                SqlCommand seatCommand = new SqlCommand(seatQuery, connection);

                seatCommand.Parameters.AddWithValue("@FlightID", flightID);
                seatCommand.Parameters.AddWithValue("@SeatNumber", seatNumber);

                seatCommand.ExecuteNonQuery();
            }
        }
    }
}
