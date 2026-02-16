using OnlineCourses.Dto.ModelDto.AppModelDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Bl.AppRepo.Student
{
    public interface IStudentService
    {
        Task<List<CourseDto>> GetAllCourses();
    }
}
