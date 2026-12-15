using HrManagement.Shared.Results;

namespace HrManagement.Domain.Errors;

public static class DomainErrors
{
    public static class Commons
    {
        public static readonly Error InvalidPagination = new(
            "Common.InvalidPagination",
            "Formato de parâmetros de paginação incorretos."
        );
        public static readonly Func<Guid, Error> IdIsInvalid = id => new Error(
            "Common.IdIsInvalid",
            $"O identificador {id} é inválido."
        );
    }

    public static class Employee
    {
        public static readonly Error NameIsRequired = new(
            "Employee.NameIsRequired",
            "O nome é obrigatório."
        );
        public static readonly Error PositionIsRequired = new(
            "Employee.PositionIsRequired",
            "A posição é obrigatória."
        );
        public static readonly Error SalaryMustBePositive = new(
            "Employee.SalaryMustBePositive",
            "O salário deve ser um valor positivo."
        );
        public static readonly Error DepartmentIsRequired = new(
            "Employee.DepartmentIsRequired",
            "O departamento é obrigatório."
        );
        public static readonly Error HireDateIsRequired = new(
            "Employee.HireDateIsRequired",
            "A data de contratação é obrigatória."
        );
        public static readonly Error NotFound = new(
            "Employee.NotFound",
            "Empregado não foi encontrado."
        );
        public static readonly Error RemoveFailed = new(
            "Employee.RemoveFailed",
            "Falha ao remover um empregado."
        );
    }

    public static class User
    {
        public static readonly Error EmailIsRequired = new(
            "User.EmailIsRequired",
            "O email é obrigatório."
        );
        public static readonly Error EmailIsInvalid = new(
            "User.EmailIsInvalid",
            "O email fornecido não é válido."
        );
        public static readonly Error PasswordHashIsRequired = new(
            "User.PasswordHashIsRequired",
            "A senha é obrigatória."
        );
        public static readonly Error EmailAlreadyInUse = new(
            "User.EmailAlreadyInUse",
            "O email já está em uso."
        );
        public static readonly Error InvalidCredentials = new(
            "User.InvalidCredentials",
            "Credenciais inválidas."
        );
    }

    public static class Department
    {
        public static readonly Error NameIsRequired = new(
            "Department.NameIsRequired",
            "O nome do departamento é obrigatório."
        );
        public static readonly Error DescriptionIsRequired = new(
            "Department.DescriptionIsRequired",
            "A descrição do departamento é obrigatória."
        );
        public static readonly Error NameIsInvalid = new(
            "Department.NameIsInvalid",
            "O nome do departamento não pode exceder 100 caracteres."
        );
        public static readonly Error DescriptionIsInvalid = new(
            "Department.DescriptionIsInvalid",
            "A descrição do departamento não pode exceder 500 caracteres."
        );
        public static readonly Error NotFound = new(
            "Department.NotFound",
            "Departamento não foi encontrado."
        );
        public static readonly Error CannotDeleteDepartmentWithEmployees = new(
            "Department.CannotDeleteDepartmentWithEmployees",
            "Não é possível deletar um departamento que possui funcionários."
        );
        public static readonly Error RemoveFailed = new(
            "Department.RemoveFailed",
            "Falha ao remover um departamento."
        );
    }
}
