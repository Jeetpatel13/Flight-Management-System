using Microsoft.Data.SqlClient;
using FlightManagement.Modules;

namespace FlightManagement
{
    internal class Program
    {
       static  string connectionString =
                "Data Source=Your SQL Server Name;Initial Catalog=FlightManagementDB;"
                + "Integrated Security=true;TrustServerCertificate=True";

        static void Main(string[] args)
        {

            // Adding Sample Data
            Database database = new Database();
            database.AddSampleData();
  

            while (true)
            {
                Console.WriteLine("\n===== FLIGHT MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register as a Customer");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");

                string select = Console.ReadLine();

                if (select == "2")
                {
                    RegisterCustomer();
                    continue;
                }
                else if (select == "3")
                {
                    Console.WriteLine("Thank you for using Flight Management System!");
                    break;
                }
                else if (select != "1")
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue;
                }

                Console.Write("\nEnter Email: ");
                string email = Console.ReadLine();

                //Console.Write("Enter Password: ");
                //string password = Console.ReadLine();

                Console.Write("Enter Password: ");

                string password = "";
                ConsoleKeyInfo key;

                do
                {
                    key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    else if (key.Key != ConsoleKey.Enter && key.Key != ConsoleKey.Backspace)
                    {
                        password += key.KeyChar;
                        Console.Write("*");
                    }

                } while (key.Key != ConsoleKey.Enter);

                Console.WriteLine();

                string query = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Password", password);

                    try
                    {
                        connection.Open();

                        SqlDataReader reader = command.ExecuteReader();

                        int userID = 0;
                        string name = "";
                        string role = "";

                        if (reader.Read())
                        {
                            userID = (int)reader["UserID"];
                            name = reader["Name"].ToString();
                            role = reader["Role"].ToString();
                        }

                        reader.Close();

                        if (userID == 0)
                        {
                            Console.WriteLine("\nInvalid email or password.");
                            continue;
                        }

                        if (role == "Admin")
                        {
                            Console.WriteLine("\nWelcome Administrator!");

                            int choice = 0;

                            while (choice != 4)
                            {
                                Console.WriteLine("\n===== ADMIN MENU =====");
                                Console.WriteLine("1. Add Flight");
                                Console.WriteLine("2. View All Flights");
                                Console.WriteLine("3. Update Flight");
                                Console.WriteLine("4. Logout");

                                Console.Write("Enter your choice: ");
                                choice = Convert.ToInt32(Console.ReadLine());

                                if (choice == 1)
                                    AddFlight();
                                else if (choice == 2)
                                    ViewAllFlights();
                                else if (choice == 3)
                                    UpdateFlight();
                                else if (choice == 4)
                                    Console.WriteLine("Logging out...");
                                else
                                    Console.WriteLine("Invalid choice. Try again.");
                            }
                        }
                        else if (role == "Customer")
                        {
                            Console.WriteLine("\nWelcome " + name + "!");

                            int customerChoice = 0;

                            while (customerChoice != 5)
                            {
                                Console.WriteLine("\n===== CUSTOMER MENU =====");
                                Console.WriteLine("1. Search Flights");
                                Console.WriteLine("2. View My Bookings");
                                Console.WriteLine("3. Book a Seat");
                                Console.WriteLine("4. Cancel My Booking");
                                Console.WriteLine("5. Logout");

                                Console.Write("Enter your choice: ");
                                customerChoice = Convert.ToInt32(Console.ReadLine());

                                if (customerChoice == 1)
                                    SearchFlights();
                                else if (customerChoice == 2)
                                    ViewMyBookings(userID);
                                else if (customerChoice == 3)
                                {
                                    Console.Write("Enter Flight ID: ");
                                    int flightID = Convert.ToInt32(Console.ReadLine());

                                    ViewAvailableSeats(flightID);

                                    Console.Write("Enter Seat Number to book: ");
                                    string seatNumber = Console.ReadLine();

                                    BookSeat(userID, flightID, seatNumber);
                                }
                                else if (customerChoice == 4)
                                    CancelMyBooking(userID);
                                else if (customerChoice == 5)
                                    Console.WriteLine("Logging out...");
                                else
                                    Console.WriteLine("Invalid choice. Try again.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Unknown user role.");
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Error: " + e.Message);
                    }
                }
            }
        }

        static void RegisterCustomer()
        {

            Console.WriteLine("\n===== CUSTOMER REGISTRATION =====");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your email: ");
            string email = Console.ReadLine();

            Console.Write("Enter your password: ");
            string password = Console.ReadLine();

            string query = "INSERT INTO Users (Name, Email, Password, Role) VALUES (@Name, @Email, @Password, @Role)";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@Role", "Customer");

                    connection.Open();

                    command.ExecuteNonQuery();

                    Console.WriteLine("\nRegistration successful!");
                    Console.WriteLine("You can now log in with your new account.");
                }
            }
           
            catch (Exception)
            {
                Console.WriteLine("\nRegistration failed. Email might already exist.");
            }
        }

        static void ViewAllFlights()
        {

            string query = "SELECT * FROM Flights";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    Console.WriteLine("\n===== ALL FLIGHTS =====");

                    while (reader.Read())
                    {
                        Console.WriteLine("----------------------------");
                        Console.WriteLine("Flight ID: " + reader["FlightID"]);
                        Console.WriteLine("Origin: " + reader["Origin"]);
                        Console.WriteLine("Destination: " + reader["Destination"]);
                        Console.WriteLine("Date: " + reader["FlightDate"]);
                        Console.WriteLine("Time: " + reader["FlightTime"]);
                        Console.WriteLine("Price: $" + reader["Price"]);
                        Console.WriteLine("Status: " + reader["Status"]);
                    }

                    reader.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }


        static void AddFlight()
        {
           
            Console.Write("Enter Origin: ");
            string origin = Console.ReadLine();

            Console.Write("Enter Destination: ");
            string destination = Console.ReadLine();

            Console.Write("Enter Flight Date (yyyy-mm-dd): ");
            DateTime date = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Enter Flight Time (HH:mm): ");
            TimeSpan time = TimeSpan.Parse(Console.ReadLine());

            Console.Write("Enter Ticket Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            string query = "INSERT INTO Flights (Origin, Destination, FlightDate, FlightTime, Price, Status) VALUES (@Origin, @Destination, @Date, @Time, @Price, 'Active'); SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Origin", origin);
                command.Parameters.AddWithValue("@Destination", destination);
                command.Parameters.AddWithValue("@Date", date);
                command.Parameters.AddWithValue("@Time", time);
                command.Parameters.AddWithValue("@Price", price);

                try
                {
                    connection.Open();

                    int flightID = Convert.ToInt32(command.ExecuteScalar());

                    for (int i = 1; i <= 8; i++)
                    {
                        string seatNumber = "A" + i;

                        string seatQuery =
                            "INSERT INTO Seats (FlightID, SeatNumber, IsBooked) VALUES (@FlightID, @SeatNumber, 0)";

                        SqlCommand seatCommand =
                            new SqlCommand(seatQuery, connection);

                        seatCommand.Parameters.AddWithValue("@FlightID", flightID);
                        seatCommand.Parameters.AddWithValue("@SeatNumber", seatNumber);

                        seatCommand.ExecuteNonQuery();
                    }

                    Console.WriteLine("\nFlight and 8 seats added successfully!");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }


        static void UpdateFlight()
        {
            
            Console.Write("Enter Flight ID to update: ");
            int flightID = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter New Origin: ");
            string origin = Console.ReadLine();

            Console.Write("Enter New Destination: ");
            string destination = Console.ReadLine();

            Console.Write("Enter New Flight Date (yyyy-mm-dd): ");
            DateTime date = Convert.ToDateTime(Console.ReadLine());

            Console.Write("Enter New Flight Time (HH:mm): ");
            TimeSpan time = TimeSpan.Parse(Console.ReadLine());

            Console.Write("Enter New Ticket Price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            string query =
                "UPDATE Flights SET Origin = @Origin, Destination = @Destination, FlightDate = @Date, FlightTime = @Time, "
                + "Price = @Price WHERE FlightID = @FlightID AND Status = 'Active'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Origin", origin);
                command.Parameters.AddWithValue("@Destination", destination);
                command.Parameters.AddWithValue("@Date", date);
                command.Parameters.AddWithValue("@Time", time);
                command.Parameters.AddWithValue("@Price", price);
                command.Parameters.AddWithValue("@FlightID", flightID);

                try
                {
                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        Console.WriteLine("\nFlight updated successfully!");
                    }
                    else
                    {
                        Console.WriteLine("\nFlight not found or already cancelled.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        static void SearchFlights()
        {
            Console.Write("\nEnter Origin: ");
            string origin = Console.ReadLine();

            Console.Write("Enter Destination: ");
            string destination = Console.ReadLine();

            Console.Write("Enter Flight Date (YYYY-MM-DD): ");
            DateTime flightDate = DateTime.Parse(Console.ReadLine());

            string query =
                "SELECT * FROM Flights WHERE Origin = @Origin AND Destination = @Destination AND FlightDate = @Date AND Status = 'Active'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Origin", origin);
                command.Parameters.AddWithValue("@Destination", destination);
                command.Parameters.AddWithValue("@Date", flightDate);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    Console.WriteLine("\n===== SEARCH RESULTS =====");

                    int count = 0;

                    while (reader.Read())
                    {
                        count++;

                        Console.WriteLine("----------------------------");
                        Console.WriteLine("Flight ID: " + reader["FlightID"]);
                        Console.WriteLine("Origin: " + reader["Origin"]);
                        Console.WriteLine("Destination: " + reader["Destination"]);
                        Console.WriteLine("Date: " + reader["FlightDate"]);
                        Console.WriteLine("Time: " + reader["FlightTime"]);
                        Console.WriteLine("Price: $" + reader["Price"]);
                    }

                    if (count == 0)
                    {
                        Console.WriteLine("No flights found.");
                    }

                    reader.Close();
                    if (count > 0)
                    {
                        Console.Write("\nEnter Flight ID to see available seats (0 to return): ");
                        int flightID = Convert.ToInt32(Console.ReadLine());

                        if (flightID != 0)
                        {
                            ViewAvailableSeats(flightID);
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }

        static void ViewAvailableSeats(int flightID)
        {
            string query =
                "SELECT SeatNumber FROM Seats INNER JOIN Flights ON Seats.FlightID = Flights.FlightID WHERE Seats.FlightID = @FlightID "
                + "AND Seats.IsBooked = 0 AND Flights.Status = 'Active'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@FlightID", flightID);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    bool found = false;

                    Console.WriteLine("\n===== AVAILABLE SEATS =====");

                    while (reader.Read())
                    {
                        found = true;
                        Console.WriteLine("Seat: " + reader["SeatNumber"]);
                    }

                    if (!found)
                    {
                        Console.WriteLine("No available seats found for this flight.");
                    }

                    reader.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }



        static void BookSeat(int userID, int flightID, string seatNumber)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlTransaction transaction = connection.BeginTransaction();

                    string updateQuery = "UPDATE Seats SET IsBooked = 1 WHERE FlightID = @FlightID AND SeatNumber = @SeatNumber AND IsBooked = 0 AND EXISTS (SELECT * FROM Flights " +
                        "WHERE Flights.FlightID = Seats.FlightID AND Flights.Status = 'Active')";

                    SqlCommand updateCommand = new SqlCommand(updateQuery, connection, transaction);

                    updateCommand.Parameters.AddWithValue("@FlightID", flightID);
                    updateCommand.Parameters.AddWithValue("@SeatNumber", seatNumber);

                    int rows = updateCommand.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        transaction.Rollback();
                        Console.WriteLine("Seat is not available or flight was not found.");
                        return;
                    }

                    string confirmationNumber = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

                    string insertQuery = "INSERT INTO Bookings (UserID, FlightID, SeatID, ConfirmationNumber, Status) " +
                        "SELECT @UserID, @FlightID, SeatID, @ConfirmationNumber, 'Confirmed' " +
                        "FROM Seats WHERE FlightID = @FlightID AND SeatNumber = @SeatNumber";

                    SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction);

                    insertCommand.Parameters.AddWithValue("@UserID", userID);
                    insertCommand.Parameters.AddWithValue("@FlightID", flightID);
                    insertCommand.Parameters.AddWithValue("@SeatNumber", seatNumber);
                    insertCommand.Parameters.AddWithValue("@ConfirmationNumber", confirmationNumber);

                    insertCommand.ExecuteNonQuery();

                    transaction.Commit();

                    Console.WriteLine("\nBooking successful!");
                    Console.WriteLine("Confirmation Number: " + confirmationNumber);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }



        static void ViewMyBookings(int userID)
        {
            string query =
                "SELECT Bookings.BookingID, Bookings.ConfirmationNumber, Bookings.Status, Flights.Origin, Flights.Destination, "
                + "Flights.FlightDate, Flights.FlightTime, Seats.SeatNumber FROM Bookings "
                + "INNER JOIN Flights ON Bookings.FlightID = Flights.FlightID INNER JOIN Seats ON Bookings.SeatID = Seats.SeatID "
                + "WHERE Bookings.UserID = @UserID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();

                    bool found = false;

                    Console.WriteLine("\n===== MY BOOKINGS =====");

                    while (reader.Read())
                    {
                        found = true;

                        Console.WriteLine("----------------------------");
                        Console.WriteLine("Booking ID: " + reader["BookingID"]);
                        Console.WriteLine("Confirmation Number: " + reader["ConfirmationNumber"]);
                        Console.WriteLine("Flight: " + reader["Origin"] + " to " + reader["Destination"]);
                        Console.WriteLine("Date: " + reader["FlightDate"]);
                        Console.WriteLine("Time: " + reader["FlightTime"]);
                        Console.WriteLine("Seat: " + reader["SeatNumber"]);
                        Console.WriteLine("Status: " + reader["Status"]);
                    }

                    if (!found)
                    {
                        Console.WriteLine("You have no bookings yet.");
                    }

                    reader.Close();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }


        static void CancelMyBooking(int userID)
        {
           

            Console.Write("Enter Booking ID to cancel: ");
            int bookingID = Convert.ToInt32(Console.ReadLine());

            string query =
                "UPDATE Bookings SET Status = 'Cancelled' WHERE BookingID = @BookingID AND UserID = @UserID AND Status = 'Confirmed'";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlTransaction transaction = null;

                try
                {
                    connection.Open();
                    transaction = connection.BeginTransaction();

                    SqlCommand command =
                        new SqlCommand(query, connection, transaction);

                    command.Parameters.AddWithValue("@BookingID", bookingID);
                    command.Parameters.AddWithValue("@UserID", userID);

                    int rows = command.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        string seatQuery =
                            "UPDATE Seats SET IsBooked = 0 WHERE SeatID = (SELECT SeatID FROM Bookings WHERE BookingID = @BookingID)";

                        SqlCommand seatCommand = new SqlCommand(seatQuery, connection, transaction);

                        seatCommand.Parameters.AddWithValue("@BookingID", bookingID);
                        seatCommand.ExecuteNonQuery();

                        transaction.Commit();

                        Console.WriteLine("Booking cancelled successfully!");
                        Console.WriteLine("The seat is now available.");
                    }
                    else
                    {
                        transaction.Rollback();

                        Console.WriteLine("Booking not found or already cancelled.");
                    }
                }
                catch (Exception e)
                {
                    if (transaction != null)
                    {
                        transaction.Rollback();
                    }

                    Console.WriteLine(e.Message);
                }
            }
        }
    }
}
