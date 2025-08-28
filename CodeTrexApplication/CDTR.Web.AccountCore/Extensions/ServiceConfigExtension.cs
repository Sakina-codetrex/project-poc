using CDTR.Interface.Repository;
using CDTR.Interface.Service;
using CDTR.Repository;
using CDTR.Service;

namespace CDTR.Web.AccountCore.Extensions
{
    public static class ServiceConfigExtension
    {
        public static void addDapperContext(this IServiceCollection services)
        {
            services.AddSingleton<IDapperContext, DapperContext>();
        }
      
        public static void ConfigureRepositoryManager(this IServiceCollection services)
        {
            //User - Repository
            services.AddScoped<IUserRepository, UserRepository>();

            //Employee - Repository
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            //Student -Repository
            services.AddScoped<IStudentRepository, StudentRepository>();
            //Customer - Repository
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            // Vendor - Repository
            services.AddScoped<IVendorRepository, VendorRepository>();
            // School - Repository
            services.AddScoped<ISchoolRepository, SchoolRepository>();
            // cascading -repository
            services.AddScoped<ILocationRepository, LocationRepository>();

        }
        public static void ConfigureServiceManager(this IServiceCollection services)
        {
            //User- Service
            services.AddScoped<IUserServices, UserServices>();

            //Employee- Service
            services.AddScoped<IEmployeeServices, EmployeeServices>();

            //Student-Service
            services.AddScoped<IStudentServices, StudentServices>();
            //Customer - Service
            services.AddScoped<ICustomerServices, CustomerServices>();
            //Vendor - Service
            services.AddScoped<IVendorServices, VendorServices>();
            //School - Service
            services.AddScoped<ISchoolServices, SchoolServices>();
            // Cascading Sevices
            services.AddScoped<ILocationServices, LocationServices>();


        }

    }
}
