using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Bl.AuthRepo.IService;
using OnlineCourses.Db.Data;
using OnlineCourses.Db.Model.AuthModel;
using OnlineCourses.Dto.ModelDto.AuthModelDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Bl.AuthRepo.Service
{
    public class AuthService : IAuthService
    {
        private readonly OCDbContext _oCDbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenGenerator _tokenGenerator;
        public AuthService(OCDbContext oCDbContext, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ITokenGenerator tokenGenerator)
        {
            _oCDbContext = oCDbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenGenerator = tokenGenerator;
        }
        public async Task<bool> AssignRole(string email, string roleName)
        {
            try
            {
                var user = await _oCDbContext.OnlCourse_Tbl.FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower());
                if (user == null)
                {
                    throw new Exception("User is not found");
                }
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName));
                }
                await _userManager.AddToRoleAsync(user, roleName);
                return true;
            }
            catch(Exception ex)
            {
                throw;
            }
        }
        public async Task<string> StudentRegistration(RegistrationDto registrationDto)
        {
            try
            {
                var data = await _oCDbContext.OnlCourse_Tbl.FirstOrDefaultAsync(x => x.Email != null && x.Email.ToLower() == registrationDto.Email.ToLower());
                if (data != null)
                {
                    throw new Exception("user is already exists");
                }

                // Create new user object
                ApplicationUser user = new ApplicationUser
                {
                    Name = registrationDto.Name,
                    FatherName = registrationDto.FatherName,
                    Gender = registrationDto.Gender,
                    Address = registrationDto.Address,
                    DOB = registrationDto.DOB,
                    UserName=registrationDto.Email,
                    Email = registrationDto.Email,
                    PhoneNumber = registrationDto.PhoneNo
                };

                // Create user with password
                var result = await _userManager.CreateAsync(user, registrationDto.Password);

                if (!result.Succeeded)
                {
                    return "Registration failed";
                }

                // Call AssignRole method
                await AssignRole(registrationDto.Email, registrationDto.Role);   // <---- 📌 yaha use ho raha hai

                return "Student registered successfully";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
        public async Task<LoginResponseDto> Login(LoginDto loginDto)
        {
            try
            {
                // Find user by email
                var user = await _userManager.FindByEmailAsync(loginDto.Email);
                if (user == null)
                    return null;

                // Check password
                var isPasswordCorrect = await _userManager.CheckPasswordAsync(user, loginDto.Password);
                if (!isPasswordCorrect)
                    return null;

                // Create UserDto object
                var userDto = new UserDto
                {
                    Name = user.Name,
                    FatherName = user.FatherName,
                    Gender = user.Gender,
                    DOB = user.DOB,
                    Address = user.Address
                };

                // Get first role
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault(); // because your DTO has ONLY string Role

                // Create LoginResponse
                var loginResponse = new LoginResponseDto
                {
                    User = userDto,
                    Token = _tokenGenerator.GenerateToken(user,role),
                    Role = role
                };

                return loginResponse;
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}
