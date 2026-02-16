using AutoMapper;
using OnlineCourses.Db.Model.AppModel;
using OnlineCourses.Db.Model.AuthModel;
using OnlineCourses.Dto.ModelDto.AppModelDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Bl.MapFolder
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseDto>().ReverseMap();
            CreateMap<Enrollment, EnrollmentDto>().ReverseMap();
            CreateMap<ApplicationUser, StudentDetailsDto>().ReverseMap();

        }
    }
}
