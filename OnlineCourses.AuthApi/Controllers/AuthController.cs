using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineCourses.Bl.AuthRepo.IService;
using OnlineCourses.Dto.ModelDto.AuthModelDto;

namespace OnlineCourses.AuthApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            try
            {
                var response = await _authService.Login(loginDto);
                return Ok(response);
            }
            catch (Exception ex)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> StudentRegistration([FromBody] RegistrationDto registrationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var result = await _authService.StudentRegistration(registrationDto);

                if (result.StartsWith("Error"))
                    return BadRequest(result);

                return Ok(new { Message = "Student registered successfully" });
            }
            catch
            {
                return StatusCode(500, "Internal server error");
            }
        }

    }
}

