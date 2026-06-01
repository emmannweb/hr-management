using Microsoft.Extensions.DependencyInjection;
using HrManagement.Application.UseCases.Employees.RegisterEmployee;
using HrManagement.Application.UseCases.Employees.GetAllEmployee;
using HrManagement.Application.UseCases.Employees.GetEmployeePaginated;
using HrManagement.Application.UseCases.Employees.GetEmployeeById;
using HrManagement.Application.UseCases.Employees.UpdateEmployee;
using HrManagement.Application.UseCases.Employees.RemoveEmployee;
using HrManagement.Application.UseCases.Authentication.RegisterUser;
using HrManagement.Application.UseCases.Authentication.LoginUser;

namespace HrManagement.Application
{
    public static class ApplicationModule
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register application services here
            services.AddUseCases();
            return services;
        }

        public static IServiceCollection AddUseCases(this IServiceCollection services)
        {
            // Register use case services here
            services.AddScoped<IRegisterEmployeeUseCase, RegisterEmployeeUseCase>();
            services.AddScoped<IGetAllEmployeeUseCase, GetAllEmployeeUseCase>();
            services.AddScoped<IGetEmployeePaginatedUseCase, GetEmployeePaginatedUseCase>();
            services.AddScoped<IGetEmployeeByIdUseCase, GetEmployeeByIdUseCase>();
            services.AddScoped<IUpdateEmployeeUseCase, UpdateEmployeeUseCase>();
            services.AddScoped<IRemoveEmployeeUseCase, RemoveEmployeeUseCase>();

            services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
            services.AddScoped<ILoginUserUseCase, LoginUserUseCase>();
            return services;
        }
    }
}