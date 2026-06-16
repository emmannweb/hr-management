using Microsoft.Extensions.DependencyInjection;
using HrManagement.Application.UseCases.Employees.RegisterEmployee;
using HrManagement.Application.UseCases.Employees.GetAllEmployee;
using HrManagement.Application.UseCases.Employees.GetEmployeePaginated;
using HrManagement.Application.UseCases.Employees.GetEmployeeById;
using HrManagement.Application.UseCases.Employees.UpdateEmployee;
using HrManagement.Application.UseCases.Employees.RemoveEmployee;
using HrManagement.Application.UseCases.Authentication.RegisterUser;
using HrManagement.Application.UseCases.Authentication.LoginUser;
using HrManagement.Application.UseCases.Departments.CreateDepartment;
using HrManagement.Application.UseCases.Departments.GetAllDepartments;
using HrManagement.Application.UseCases.Departments.GetDepartmentById;
using HrManagement.Application.UseCases.Departments.GetDepartmentsPaginated;
using HrManagement.Application.UseCases.Departments.UpdateDepartment;
using HrManagement.Application.UseCases.Departments.DeleteDepartment;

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
            // Register Employee use case services here
            services.AddScoped<IRegisterEmployeeUseCase, RegisterEmployeeUseCase>();
            services.AddScoped<IGetAllEmployeeUseCase, GetAllEmployeeUseCase>();
            services.AddScoped<IGetEmployeePaginatedUseCase, GetEmployeePaginatedUseCase>();
            services.AddScoped<IGetEmployeeByIdUseCase, GetEmployeeByIdUseCase>();
            services.AddScoped<IUpdateEmployeeUseCase, UpdateEmployeeUseCase>();
            services.AddScoped<IRemoveEmployeeUseCase, RemoveEmployeeUseCase>();

            // Register Authentication use case services here
            services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
            services.AddScoped<ILoginUserUseCase, LoginUserUseCase>();

            // Register Department use case services here
            services.AddScoped<ICreateDepartmentUseCase, CreateDepartmentUseCase>();
            services.AddScoped<IGetAllDepartmentsUseCase, GetAllDepartmentsUseCase>();
            services.AddScoped<IGetDepartmentByIdUseCase, GetDepartmentByIdUseCase>();
            services.AddScoped<IGetDepartmentsPaginatedUseCase, GetDepartmentsPaginatedUseCase>();
            services.AddScoped<IUpdateDepartmentUseCase, UpdateDepartmentUseCase>();
            services.AddScoped<IDeleteDepartmentUseCase, DeleteDepartmentUseCase>();

            return services;
        }
    }
}