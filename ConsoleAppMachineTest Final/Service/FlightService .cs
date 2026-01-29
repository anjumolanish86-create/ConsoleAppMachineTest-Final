using ClassLibraryInputValidations;
using ConsoleAppMachineTest_Final.Model;
using ConsoleAppMachineTest_Final.Repositry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest_Final.Service
{
    public class FlightService:IFlightService
    {
        private readonly IFlightRepository _flightRepository;

        // Constructor Injection
        public FlightService(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        // ADD FLIGHT SCHEDULE
        public async Task AddFlightScheduleAsync(FlightSchedule schedule)
        {
            string error;

            bool isValid = InputValidator.ValidateFlightSchedule(
                schedule.FlightId,
                schedule.DepAirportId,
                schedule.ArrAirportId,
                schedule.DepDate,
                schedule.DepTime,
                schedule.ArrDate,
                schedule.ArrTime,
                out error
            );

            if (!isValid)
                throw new System.Exception(error);

            await _flightRepository.AddFlightScheduleAsync(schedule);
        }

        // LIST ALL FLIGHTS
        public async Task<List<FlightScheduleView>> GetAllFlightsAsync()
        {
            return await _flightRepository.GetAllFlightsAsync();
        }

        // SEARCH FLIGHT
        public async Task<List<FlightScheduleView>> SearchFlightAsync(int? flightId, int? scheduleId)
        {
            return await _flightRepository.SearchFlightAsync(flightId, scheduleId);
        }

        // UPDATE FLIGHT SCHEDULE
        public async Task UpdateFlightScheduleAsync(FlightSchedule schedule)
        {
            await _flightRepository.UpdateFlightScheduleAsync(schedule);
        }
    }
}
