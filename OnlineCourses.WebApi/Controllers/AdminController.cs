using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineCourses.Bl.AppRepo.Admin;
using OnlineCourses.Dto.ModelDto.AppModelDto;

namespace OnlineCourses.WebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IService _service;
        public AdminController(IService service)
        {
            _service = service;
        }
        [HttpPost]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult>CreateNewCourse(CourseDto courseDto)
        {
            await _service.CreateNewCourse(courseDto);
            return Ok();
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllCourse()
        {
            var result = await _service.GetAllCourses();
            return Ok(result);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>GetCourseById(int id)
        {
            var result = await _service.GetCourseById(id);
            return Ok(result);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>UpdateCourse(CourseDto courseDto)
        {
            await _service.UpdateCourse(courseDto);
            return Ok();
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>DeleteCourse(int id)
        {
            await _service.DeleteCourse(id);
            return Ok();
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllStudent()
        {
            var result = await _service.GetAllStudent();
            return Ok(result);
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllEnrolled()
        {
            var result = await _service.GetAllEnrolled();
            return Ok(result);
        }
    }
}
