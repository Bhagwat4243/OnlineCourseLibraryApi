using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnlineCourses.Db.Model.AuthModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineCourses.Db.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            string instructorEmail = "bhagwatchauhan2003@gmail.com";   

            string instructorPassword = "Bhagwat@123";              

            var instructor = await userManager.FindByEmailAsync(instructorEmail);

            if (instructor == null)
            {
                instructor = new ApplicationUser
                {
                    UserName = "instructor",
                    Email = instructorEmail,        
                    Name = "Admin Instructor" ,
                    FatherName = "Mr. Kamala Singh Chauhan",
                    Gender = "Male",
                    Address = "Dullahapur,Ghazipur",
                    DOB = new DateOnly(2003, 04, 09),
                    PhoneNumber = "9119973229"
                };

                var result = await userManager.CreateAsync(instructor, instructorPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(instructor, "Admin");
                }

            }
        }
    }
}
