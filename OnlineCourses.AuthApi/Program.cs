
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineCourses.Bl.AuthRepo.IService;
using OnlineCourses.Bl.AuthRepo.Service;
using OnlineCourses.Db.Data;
using OnlineCourses.Db.Model.AuthModel;
using OnlineCourses.Dto.ModelDto.AuthModelDto;
using System;
using System.Threading.Tasks;

namespace OnlineCourses.AuthApi
{
    public class Program
    {
        public static async Task Main(string[] args)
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
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                 .AddEntityFrameworkStores<OCDbContext>()
                    .AddDefaultTokenProviders();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtOptions"));
            builder.Services.AddScoped<ITokenGenerator, TokenGenerator>();

            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
               await SeedData.InitializeAsync(scope.ServiceProvider);
            }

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
