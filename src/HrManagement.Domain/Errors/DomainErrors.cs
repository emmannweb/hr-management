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
        public static readonly Error NotFound = new(
            "Employee.NotFound",
            "Empregado não foi encontrado."
        );
        public static readonly Error RemoveFailed = new(
            "Employee.RemoveFailed",
            "Falha ao remover um empregado."
        );
    }
}
