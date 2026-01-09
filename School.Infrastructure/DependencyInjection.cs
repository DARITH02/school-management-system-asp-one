using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using School.Application.Classes.Interfaces;
using School.Application.Parents.Interfaces;
using School.Application.Students.Interfaces;
using School.Application.Teachers.Interfaces;
using School.Application.Users.Interfaces;
using School.Infrastructure.Data;
using School.Infrastructure.Repositories;

namespace School.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<SchoolDbContext>(options =>
                options.UseSqlServer(connectionString));

         services.AddScoped<IStudentRepository, StudentRepository>();
         services.AddScoped<IParentRepository, ParentRepository>();
         services.AddScoped<ITeacherRepository, TeacherRepository>();
         services.AddScoped<IClassRepository, ClassRepository>();
         services.AddScoped<IUserRepository, UserRepository>();

         return services;
        }
    }
}
