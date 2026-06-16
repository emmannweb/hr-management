using HrManagement.Application.UseCases.Employees.GetAllEmployee;
using HrManagement.Domain.Entities;
using HrManagement.Domain.Repositories;
using Moq;

namespace HrManagement.Tests.Application.UseCases.Employees
{
    public class GetAllEmployeeUseCaseTest
    {
        private readonly Mock<IEmployeeRepository> _repositoryMock;
        private readonly GetAllEmployeeUseCase _useCase;
        public GetAllEmployeeUseCaseTest()
        {
            _repositoryMock = new Mock<IEmployeeRepository>();
            _useCase = new GetAllEmployeeUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task Should_Get_All_Employees_Successfully()
        {
            // Arrange
            var employees = new List<Employee>
            {
                Employee.Create(Guid.NewGuid(), "John Doe", "Software Engineer", 60000m, DateOnly.FromDateTime(DateTime.Now)).Value,
                Employee.Create(Guid.NewGuid(), "Jane Smith", "Project Manager", 80000m, DateOnly.FromDateTime(DateTime.Now)).Value
            };
            _repositoryMock
                .Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(employees);

            // Act
            var result = await _useCase.ExecuteAsync(CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Contains(result, e => e.Name == "John Doe" && e.Position == "Software Engineer" && e.Salary == 60000m);
            Assert.Contains(result, e => e.Name == "Jane Smith" && e.Position == "Project Manager" && e.Salary == 80000m);


            _repositoryMock.Verify(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}