using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Db.Data;
using OnlineCourses.Db.Model.AuthModel;
using OnlineCourses.Dto.ModelDto.AppModelDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Bl.AppRepo.Student
{
    public class StudentService : IStudentService
    {
        private readonly OCDbContext _oCDbContext;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public StudentService(OCDbContext oCDbContext, IMapper mapper, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _mapper = mapper;
            _oCDbContext = oCDbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task<List<CourseDto>> GetAllCourses()
        {
            try
            {
                var result = await _oCDbContext.Courses_Tbl.ToListAsync();
                if (result == null)
                {
                    throw new Exception();
                }
                var data = _mapper.Map<List<CourseDto>>(result);
                return data;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
