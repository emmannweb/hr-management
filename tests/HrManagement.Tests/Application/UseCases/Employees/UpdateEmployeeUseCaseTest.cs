using HrManagement.Application.UseCases.Employees.UpdateEmployee;
using HrManagement.Domain.Entities;
using HrManagement.Domain.Repositories;
using Moq;

namespace HrManagement.Tests.Application.UseCases.Employees
{
    public class UpdateEmployeeUseCaseTest
    {
        private readonly Mock<IEmployeeRepository> _repositoryMock;
        private readonly UpdateEmployeeUseCase _useCase;

        public UpdateEmployeeUseCaseTest()
        {
            _repositoryMock = new Mock<IEmployeeRepository>();
            _useCase = new UpdateEmployeeUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task Should_Update_Employee_Successfully()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var existingEmployeeResult = Employee.Create(Guid.NewGuid(), "John Doe", "Software Engineer", 60000m, DateOnly.FromDateTime(DateTime.Now));
            var existingEmployee = existingEmployeeResult.Value;

            var input = new UpdateEmployeeInput
            {
                Name = "John Doe Updated",
                Position = "Senior Software Engineer",
                Salary = 80000m,
            };

            _repositoryMock
                    .Setup(repo => repo.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(existingEmployee);

            _repositoryMock
                    .Setup(repo => repo.UpdateAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync(true);

            // Act
            var result = await _useCase.ExecuteAsync(employeeId, input, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal("John Doe Updated", existingEmployee.Name);
            Assert.Equal("Senior Software Engineer", existingEmployee.Position);
            Assert.Equal(80000m, existingEmployee.Salary);

            _repositoryMock.Verify(repo => repo.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()), Times.Once);
            _repositoryMock.Verify(repo => repo.UpdateAsync(It.Is<Employee>(e =>
                e.Id == existingEmployee.Id &&
                e.Name == "John Doe Updated" &&
                e.Position == "Senior Software Engineer" &&
                e.Salary == 80000m
            ), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}