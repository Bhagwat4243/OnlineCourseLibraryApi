using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using OnlineCourses.Dto.ModelDto.AppModelDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Bl.AppRepo.Admin
{
    public interface IService
    {
        Task<List<StudentDetailsDto>> GetAllStudent();
        Task CreateNewCourse(CourseDto courseDto);
        Task<List<CourseDto>> GetAllCourses();
        Task<CourseDto> GetCourseById(int id);
        Task UpdateCourse(CourseDto courseDto);
        Task DeleteCourse(int id);
        Task<List<EnrollmentDto>> GetAllEnrolled();
    }
}
