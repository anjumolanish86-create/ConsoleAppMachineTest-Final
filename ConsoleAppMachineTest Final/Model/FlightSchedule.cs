using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest_Final.Model
{
    public class FlightSchedule
    {
        public int ScheduleId { get; set; }
        public int FlightId { get; set; }
        public int DepAirportId { get; set; }
        public int ArrAirportId { get; set; }
        public DateTime DepDate { get; set; }
        public TimeSpan DepTime { get; set; }
        public DateTime ArrDate { get; set; }
        public TimeSpan ArrTime { get; set; }
    }
}
