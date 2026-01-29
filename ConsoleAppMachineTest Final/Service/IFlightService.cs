using ConsoleAppMachineTest_Final.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest_Final.Service
{
   public interface IFlightService
    {
        Task AddFlightScheduleAsync(FlightSchedule schedule);

        Task<List<FlightScheduleView>> GetAllFlightsAsync();

        Task<List<FlightScheduleView>> SearchFlightAsync(int? flightId, int? scheduleId);

        Task UpdateFlightScheduleAsync(FlightSchedule schedule);
    }
}
