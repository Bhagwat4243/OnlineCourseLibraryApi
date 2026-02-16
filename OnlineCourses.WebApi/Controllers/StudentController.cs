using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineCourses.Bl.AppRepo.Admin;
using OnlineCourses.Bl.AppRepo.Student;

namespace OnlineCourses.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;
        public StudentController(IStudentService service)
        {
            _service = service;
        }
        [HttpGet]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetCourses()
        {
            var result = await _service.GetAllCourses();
            return Ok(result);
        }
    }
}
