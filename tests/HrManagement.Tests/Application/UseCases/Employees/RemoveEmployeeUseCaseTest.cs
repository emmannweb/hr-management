using HrManagement.Application.UseCases.Employees.RemoveEmployee;
using HrManagement.Domain.Entities;
using HrManagement.Domain.Repositories;
using Moq;

namespace HrManagement.Tests.Application.UseCases.Employees
{
    public class RemoveEmployeeUseCaseTest
    {
        private readonly Mock<IEmployeeRepository> _repositoryMock;
        private readonly RemoveEmployeeUseCase _useCase;

        public RemoveEmployeeUseCaseTest()
        {
            _repositoryMock = new Mock<IEmployeeRepository>();
            _useCase = new RemoveEmployeeUseCase(_repositoryMock.Object);
        }

        [Fact]
        public async Task Should_Remove_Employee_Successfully()
        {
            // Arrange
            var employeeId = Guid.NewGuid();
            var employee = Employee.Create(Guid.NewGuid(), "John Doe", "Software Engineer", 95000m, DateOnly.FromDateTime(DateTime.Now)).Value;

            _repositoryMock
                .Setup(repo => repo.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(employee);

            _repositoryMock
                .Setup(repo => repo.DeleteAsync(employee, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await _useCase.ExecuteAsync(employeeId, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);

            _repositoryMock.Verify(repo => repo.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()), Times.Once);
            _repositoryMock.Verify(repo => repo.DeleteAsync(employee, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}