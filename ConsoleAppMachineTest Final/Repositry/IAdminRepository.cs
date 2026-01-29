using ConsoleAppMachineTest_Final.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest_Final.Repositry
{
    public interface IAdminRepository
    {
        Task<Admin> LoginAsync(string username, string password);

    }
}
