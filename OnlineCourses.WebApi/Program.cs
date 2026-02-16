
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Bl.AppRepo.Admin;
using OnlineCourses.Bl.AppRepo.Student;
using OnlineCourses.Bl.MapFolder;
using OnlineCourses.Db.Data;
using OnlineCourses.Db.Model.AuthModel;
using OnlineCourses.WebApi.Extension;

namespace OnlineCourses.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<OCDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("defaultconnection"),
                    opt => opt.MigrationsAssembly("OnlineCourses.Db"));
            });
            builder.Services.AddScoped<IService, Implementation>();
            builder.Services.AddScoped<IStudentService, StudentService>();
            builder.Services.AddAutoMapper(typeof(MappingProfile));
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
               .AddEntityFrameworkStores<OCDbContext>()
               .AddDefaultTokenProviders();

            builder.Services.AddAuthentication();
            builder.AddTokenConfiguration();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
