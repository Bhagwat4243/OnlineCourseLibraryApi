using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Bl.AuthRepo.IService;
using OnlineCourses.Db.Data;
using OnlineCourses.Db.Model.AppModel;
using OnlineCourses.Db.Model.AuthModel;
using OnlineCourses.Dto.ModelDto.AppModelDto;
using OnlineCourses.Dto.ModelDto.AuthModelDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Bl.AppRepo.Admin
{
    public class Implementation : IService
    {
        private readonly OCDbContext _oCDbContext;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public Implementation(OCDbContext oCDbContext,IMapper mapper,UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            _mapper = mapper;
            _oCDbContext = oCDbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task CreateNewCourse(CourseDto courseDto)
        {
            try
            {
                if (courseDto == null)
                {
                    throw new Exception();
                }
                var data = _mapper.Map<Course>(courseDto);
                data.CreatedOn = DateTime.UtcNow;
                data.UpdateOn = null;
                data.IsActive = true;
                await _oCDbContext.Courses_Tbl.AddAsync(data);
                await _oCDbContext.SaveChangesAsync();
            } 
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task DeleteCourse(int id)
        {
            try
            {
                var data = await _oCDbContext.Courses_Tbl.FindAsync(id);
                if (data == null)
                {
                    throw new Exception();
                }
                 _oCDbContext.Remove(data);
                await _oCDbContext.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<CourseDto>> GetAllCourses()
        {
            try
            {
                var data = await _oCDbContext.Courses_Tbl.ToListAsync();
                if (data == null)
                {
                    throw new Exception("course is not available");
                }
                var result=_mapper.Map<List<CourseDto>>(data);
                return result;
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<List<EnrollmentDto>> GetAllEnrolled()
        {
            try
            {
                var data = await _oCDbContext.Enrollments_Tbl.ToListAsync();
                if (data == null)
                {
                    throw new Exception();
                }
                var result = _mapper.Map<List<EnrollmentDto>>(data);
                return result;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<List<StudentDetailsDto>> GetAllStudent()
        {
            try
            {
                var students = await _userManager.GetUsersInRoleAsync("Student");
                return _mapper.Map<List<StudentDetailsDto>>(students);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task<CourseDto> GetCourseById(int id)
        {
            try
            {
                var data = await _oCDbContext.Courses_Tbl.FindAsync(id);
                if (data == null)
                {
                    throw new Exception();
                }
                var result = _mapper.Map<CourseDto>(data);
                return result;
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public async Task UpdateCourse(CourseDto courseDto)
        {
            try
            {
                if (courseDto == null)
                {
                    throw new Exception();
                }
                var data = await _oCDbContext.Courses_Tbl.FirstOrDefaultAsync(x => x.Id == courseDto.Id);
                if (data == null)
                {
                    throw new Exception();
                }
                _mapper.Map(courseDto,data);
                data.UpdateOn = DateTime.UtcNow;
                data.CreatedOn = null;
                data.IsActive = true;
                await _oCDbContext.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
