using ConsoleAppMachineTest_Final.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppMachineTest_Final.Service
{
   public interface IAdminService
    {
        Task<Admin> LoginAsync(string username, string password);
    }
}
