using HrManagement.Application.UseCases.Employees.GetEmployeePaginated;
using HrManagement.Domain.Entities;
using HrManagement.Domain.Repositories;
using Moq;


namespace HrManagement.Tests.Application.UseCases.Employees
{
    public class GetEmployeePaginatedUseCaseTest
    {
        private readonly Mock<IEmployeeRepository> _repositoryMock;
        private readonly GetEmployeePaginatedUseCase _useCase;

        public GetEmployeePaginatedUseCaseTest()
        {
            _repositoryMock = new Mock<IEmployeeRepository>();
            _useCase = new GetEmployeePaginatedUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task Should_Get_Paginated_Employees_Successfully()
        {
            // Arrange
            int pageNumber = 1;
            int pageSize = 10;
            string? name = null;

            var employees = new List<Employee>
            {
                Employee.Create(Guid.NewGuid(), "John Doe", "Software Engineer", 60000m, DateOnly.FromDateTime(DateTime.Now)).Value,
                Employee.Create(Guid.NewGuid(), "Jane Smith", "Project Manager", 80000m, DateOnly.FromDateTime(DateTime.Now)).Value,
                Employee.Create(Guid.NewGuid(), "Bob Johnson", "QA Engineer", 50000m, DateOnly.FromDateTime(DateTime.Now)).Value
            };
            _repositoryMock
                .Setup(repo => repo.GetPaginatedAsync(pageNumber, pageSize, name, It.IsAny<CancellationToken>()))
                .ReturnsAsync((employees.Count, employees));

            // Act
            var result = await _useCase.ExecuteAsync(pageNumber, pageSize, name, CancellationToken.None);
            // Assert
            var paginatedResult = result.Value;
            Assert.NotNull(result);
            Assert.Equal(pageNumber, paginatedResult.PageNumber);
            Assert.Equal(pageSize, paginatedResult.PageSize);
            Assert.Equal(employees.Count, paginatedResult.Items.Count());
            Assert.Contains(paginatedResult.Items, e => e.Name == "John Doe" && e.Position == "Software Engineer" && e.Salary == 60000m);
            Assert.Contains(paginatedResult.Items, e => e.Name == "Jane Smith" && e.Position == "Project Manager" && e.Salary == 80000m);
            Assert.Contains(paginatedResult.Items, e => e.Name == "Bob Johnson" && e.Position == "QA Engineer" && e.Salary == 50000m);
        }
    }
}