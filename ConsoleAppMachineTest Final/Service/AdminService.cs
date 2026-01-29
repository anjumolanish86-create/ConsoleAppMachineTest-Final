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
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        // Constructor Injection
        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public async Task<Admin> LoginAsync(string username, string password)
        {
            // Validation
            if (!InputValidator.ValidateLogin(username, password))
                return null;

            // Repository call
            return await _adminRepository.LoginAsync(username, password);
        }
    }
}
