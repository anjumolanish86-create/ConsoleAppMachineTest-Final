using ConsoleAppMachineTest_Final.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest_Final.Repositry
{
    public class FlightRepository : IFlightRepository
    {
        private readonly string _connectionString;

        public FlightRepository()
        {
            _connectionString =
                ConfigurationManager.ConnectionStrings["CsWin"].ConnectionString;
        }
      #region add flight schedule
        public  async Task AddFlightScheduleAsync(FlightSchedule schedule)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_AddFlightSchedule", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FlightId", schedule.FlightId);
                cmd.Parameters.AddWithValue("@DepAirportId", schedule.DepAirportId);
                cmd.Parameters.AddWithValue("@ArrAirportId", schedule.ArrAirportId);
                cmd.Parameters.AddWithValue("@DepDate", schedule.DepDate);
                cmd.Parameters.AddWithValue("@DepTime", schedule.DepTime);
                cmd.Parameters.AddWithValue("@ArrDate", schedule.ArrDate);
                cmd.Parameters.AddWithValue("@ArrTime", schedule.ArrTime);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
        #endregion


        #region flight schedule view
        public  async Task<List<FlightScheduleView>> GetAllFlightsAsync()
        {
            List<FlightScheduleView> flights = new List<FlightScheduleView>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_ListAllFlights", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                await con.OpenAsync();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        flights.Add(MapFlightScheduleView(reader));
                    }
                }
            }
            return flights;
        }
        #endregion

        #region  flight search 

        public  async Task<List<FlightScheduleView>> SearchFlightAsync(int? flightId, int? scheduleId)
        {
            List<FlightScheduleView> flights = new List<FlightScheduleView>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_SearchFlight", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FlightId", (object)flightId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ScheduleId", (object)scheduleId ?? DBNull.Value);

                await con.OpenAsync();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        flights.Add(MapFlightScheduleView(reader));
                    }
                }
            }
            return flights;
        }


        #endregion


        #region update flight schedule
        public  async Task UpdateFlightScheduleAsync(FlightSchedule schedule)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateFlightSchedule", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ScheduleId", schedule.ScheduleId);
                cmd.Parameters.AddWithValue("@DepAirportId", schedule.DepAirportId);
                cmd.Parameters.AddWithValue("@ArrAirportId", schedule.ArrAirportId);
                cmd.Parameters.AddWithValue("@DepDate", schedule.DepDate);
                cmd.Parameters.AddWithValue("@DepTime", schedule.DepTime);
                cmd.Parameters.AddWithValue("@ArrDate", schedule.ArrDate);
                cmd.Parameters.AddWithValue("@ArrTime", schedule.ArrTime);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
        #endregion

        #region a mapper method for thr search ans list

        private FlightScheduleView MapFlightScheduleView(SqlDataReader reader)
        {
            return new FlightScheduleView
            {
                ScheduleId = Convert.ToInt32(reader["ScheduleId"]),
                FlightName = reader["FlightName"].ToString(),
                DepartureAirport = reader["DepartureAirport"].ToString(),
                ArrivalAirport = reader["ArrivalAirport"].ToString(),
                DepDate = Convert.ToDateTime(reader["DepDate"]),
                DepTime = (TimeSpan)reader["DepTime"],
                ArrDate = Convert.ToDateTime(reader["ArrDate"]),
                ArrTime = (TimeSpan)reader["ArrTime"]
            };
            #endregion
        }

    }
    
}
