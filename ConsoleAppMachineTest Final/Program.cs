using ConsoleAppMachineTest_Final.Model;
using ConsoleAppMachineTest_Final.Repositry;
using ConsoleAppMachineTest_Final.Service;

namespace ConsoleAppMachineTest_Final
{
    public  class Program
    {
        
        


        private static IAdminService _adminService;
        private static IFlightService _flightService;

        static async Task Main(string[] args)
        {
            _adminService = new AdminService(new AdminRepositorycs());
            _flightService = new FlightService(new FlightRepository());

            if (await LoginMenu())
                await MainMenu();
        }

        // ---------------- LOGIN ----------------
        private static async Task<bool> LoginMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== ADMIN LOGIN =====");

                Console.Write("Username: ");
                string username = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                var admin = await _adminService.LoginAsync(username, password);

                if (admin != null)
                {
                    Console.WriteLine("\nLogin Successful!");
                    Pause();
                    return true;
                }

                Console.WriteLine("\nInvalid credentials. Try again.");
                Pause();
            }
        }

        // ---------------- MAIN MENU ----------------
        private static async Task MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== FLY WITH ME DASHBOARD =====");
                Console.WriteLine("1. List All Flight Details");
                Console.WriteLine("2. Search Flight");
                Console.WriteLine("3. Add Flight Schedule");
                Console.WriteLine("4. Update Flight Schedule");
                Console.WriteLine("5. Exit");

                int choice = ReadInt("Enter choice: ");

                switch (choice)
                {
                    case 1:
                        await ListAllFlights();
                        break;

                    case 2:
                        await SearchFlight();
                        break;

                    case 3:
                        await AddFlightSchedule();
                        break;

                    case 4:
                        await UpdateFlightSchedule();
                        break;

                    case 5:
                        return;

                    default:
                        ShowError("Invalid menu choice");
                        break;
                }
            }
        }

        // ---------------- LIST ----------------
        private static async Task ListAllFlights()
        {
            Console.Clear();
            var flights = await _flightService.GetAllFlightsAsync();

            Console.WriteLine("===== ALL FLIGHTS =====");
            foreach (var f in flights)
                PrintFlight(f);

            Pause();
        }

        // ---------------- SEARCH ----------------
        private static async Task SearchFlight()
        {
            Console.Clear();
            Console.WriteLine("1. Search by Flight Id");
            Console.WriteLine("2. Search by Schedule Id");

            int option = ReadInt("Enter option: ");
            int id = ReadInt("Enter Id: ");

            var result = option == 1
                ? await _flightService.SearchFlightAsync(id, null)
                : await _flightService.SearchFlightAsync(null, id);

            Console.Clear();
            foreach (var f in result)
                PrintFlight(f);

            Pause();
        }

        // ---------------- ADD ----------------
        private static async Task AddFlightSchedule()
        {
            Console.Clear();
            FlightSchedule schedule = ReadScheduleInput();

            try
            {
                await _flightService.AddFlightScheduleAsync(schedule);
                Console.WriteLine("\nFlight Schedule Added Successfully");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }

            Pause();
        }

        // ---------------- UPDATE ----------------
        private static async Task UpdateFlightSchedule()
        {
            Console.Clear();
            int scheduleId = ReadInt("Enter Schedule Id: ");

            FlightSchedule schedule = ReadScheduleInput();
            schedule.ScheduleId = scheduleId;

            try
            {
                await _flightService.UpdateFlightScheduleAsync(schedule);
                Console.WriteLine("\nFlight Schedule Updated Successfully");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }

            Pause();
        }

        // ---------------- READ INPUT WITH WHILE ----------------
        private static FlightSchedule ReadScheduleInput()
        {
            int flightId = ReadInt("Flight Id: ");
            int depAirport = ReadInt("Departure Airport Id: ");
            int arrAirport = ReadInt("Arrival Airport Id: ");

            DateTime depDate = ReadDate("Departure Date (yyyy-mm-dd): ");
            TimeSpan depTime = ReadTime("Departure Time (hh:mm): ");

            DateTime arrDate = ReadDate("Arrival Date (yyyy-mm-dd): ");
            TimeSpan arrTime = ReadTime("Arrival Time (hh:mm): ");

            return new FlightSchedule
            {
                FlightId = flightId,
                DepAirportId = depAirport,
                ArrAirportId = arrAirport,
                DepDate = depDate,
                DepTime = depTime,
                ArrDate = arrDate,
                ArrTime = arrTime
            };
        }

        // ---------------- INPUT HELPERS ----------------
        private static int ReadInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value) && value > 0)
                    return value;

                ShowError("Enter a valid positive number");
            }
        }

        private static DateTime ReadDate(string message)
        {
            DateTime date;
            while (true)
            {
                Console.Write(message);
                if (DateTime.TryParse(Console.ReadLine(), out date))
                    return date.Date;

                ShowError("Invalid date format");
            }
        }

        private static TimeSpan ReadTime(string message)
        {
            TimeSpan time;
            while (true)
            {
                Console.Write(message);
                if (TimeSpan.TryParse(Console.ReadLine(), out time))
                    return time;

                ShowError("Invalid time format");
            }
        }

        // ---------------- DISPLAY HELPERS ----------------
        private static void PrintFlight(FlightScheduleView f)
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Schedule Id : {f.ScheduleId}");
            Console.WriteLine($"Flight      : {f.FlightName}");
            Console.WriteLine($"From        : {f.DepartureAirport}");
            Console.WriteLine($"To          : {f.ArrivalAirport}");
            Console.WriteLine($"Departure   : {f.DepDate:d} {f.DepTime}");
            Console.WriteLine($"Arrival     : {f.ArrDate:d} {f.ArrTime}");
        }

        private static void ShowError(string message)
        {
            Console.WriteLine($"Error: {message}");
            Console.WriteLine("Try again...\n");
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
