using OnlineCourses.Dto.ModelDto.AuthModelDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Bl.AuthRepo.IService
{
    public interface IAuthService
    {
        Task<string> StudentRegistration(RegistrationDto registrationDto);
        Task<bool> AssignRole(string email, string roleName);
        Task<LoginResponseDto> Login(LoginDto loginDto);
    }
}
