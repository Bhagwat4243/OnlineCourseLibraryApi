using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Db.Model.AppModel;
using OnlineCourses.Db.Model.AuthModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Db.Data
{
    public class OCDbContext:IdentityDbContext<ApplicationUser>
    {
        public OCDbContext(DbContextOptions<OCDbContext>options):base (options)
        {
            
        }
        public DbSet<ApplicationUser> OnlCourse_Tbl { get; set; }
        public DbSet<Course> Courses_Tbl { get; set; }
        public DbSet<Enrollment> Enrollments_Tbl { get; set; }
    }
}
