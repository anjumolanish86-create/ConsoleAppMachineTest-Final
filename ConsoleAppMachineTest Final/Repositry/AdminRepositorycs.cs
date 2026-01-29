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
    public class AdminRepositorycs:IAdminRepository
    {
        private readonly string _connectionString;

        public AdminRepositorycs()
        {
            _connectionString =
                ConfigurationManager.ConnectionStrings["CsWin"].ConnectionString;
        }

        public async Task<Admin> LoginAsync(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_AdminLogin", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserName", username);
                cmd.Parameters.AddWithValue("@Password", password);

                await con.OpenAsync();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Admin
                        {
                            AdminId = reader.GetInt32(0),
                            UserName = reader.GetString(1)
                        };
                    }
                }
            }
            return null;
        }
    }
}
