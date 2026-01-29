namespace ClassLibraryInputValidations
{
    public class InputValidator
    {
        // Validate Admin Login
        public static bool ValidateLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            if (string.IsNullOrWhiteSpace(password))
                return false;

            return true;
        }

        // Validate Flight Schedule Inputs
        public static bool ValidateFlightSchedule(
            int flightId,
            int depAirportId,
            int arrAirportId,
            DateTime depDate,
            TimeSpan depTime,
            DateTime arrDate,
            TimeSpan arrTime,
            out string errorMessage)
        {
            errorMessage = "";

            if (flightId <= 0)
            {
                errorMessage = "Invalid Flight Id";
                return false;
            }

            if (depAirportId <= 0 || arrAirportId <= 0)
            {
                errorMessage = "Invalid Airport Id";
                return false;
            }

            if (depAirportId == arrAirportId)
            {
                errorMessage = "Departure and Arrival airports cannot be the same";
                return false;
            }

            if (depDate.Date < DateTime.Today)
            {
                errorMessage = "Departure date cannot be in the past";
                return false;
            }

            if (arrDate.Date < depDate.Date)
            {
                errorMessage = "Arrival date cannot be before departure date";
                return false;
            }

            if (depDate.Date == arrDate.Date && arrTime <= depTime)
            {
                errorMessage = "Arrival time must be after departure time";
                return false;
            }

            return true;
        }
    }
}

    

