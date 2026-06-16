
using HrManagement.Application.UseCases.Employees.RegisterEmployee;
using HrManagement.Domain.Entities;
using HrManagement.Domain.Repositories;
using Moq;

namespace HrManagement.Tests.Application.UseCases.Employees
{
    public class RegisterEmployeeUseCaseTest
    {
        private readonly Mock<IEmployeeRepository> _repositoryMock;
        private readonly RegisterEmployeeUseCase _useCase;
        public RegisterEmployeeUseCaseTest()
        {
            _repositoryMock = new Mock<IEmployeeRepository>();
            _useCase = new RegisterEmployeeUseCase(_repositoryMock.Object);
        }


        [Fact]
        public async Task Should_Register_Employee_Successfully()
        {
            // Arrange
            var input = new RegisterEmployeeInput
            {
                DepartmentId = Guid.NewGuid(),
                Name = "John Doe",
                Position = "Software Engineer",
                Salary = 60000m,
                HireDate = DateOnly.FromDateTime(DateTime.Now)
            };

            _repositoryMock
                    .Setup(repo => repo.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
                    .Returns(Task.CompletedTask);

            // Act
            var result = await _useCase.ExecuteAsync(input, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);

            _repositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);

        }
    }
}