using Moq;
using HrManagement.Application.UseCases.Employees.GetEmployeeById;
using HrManagement.Domain.Entities;
using HrManagement.Domain.Repositories;


namespace HrManagement.Tests.Application.UseCases.Employees
{

    public class GetEmployeeByIdUseCaseTest
    {
        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock;
        private readonly GetEmployeeByIdUseCase _getEmployeeByIdUseCase;

        public GetEmployeeByIdUseCaseTest()
        {
            _employeeRepositoryMock = new Mock<IEmployeeRepository>();
            _getEmployeeByIdUseCase = new GetEmployeeByIdUseCase(_employeeRepositoryMock.Object);
        }

        [Fact(DisplayName = "Should get Employee by Id successfully")]
        public async Task ShouldGetEmployeeByIdSuccessfully()
        {

            var employee = Employee.Create(
                    Guid.NewGuid(),
                    name: "Sample Todo",
                    position: "Developer",
                    salary: 50000m,
                    hireDate: DateOnly.FromDateTime(DateTime.Now)
                );

            var result = employee.Value;

            // Arrange
            var employeeId = result.Id;

            _employeeRepositoryMock
                .Setup(repo => repo.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(result);

            // Act
            var res = await _getEmployeeByIdUseCase.ExecuteAsync(employeeId, cancellationToken: CancellationToken.None);
            // Assert
            Assert.NotNull(res);
            Assert.Equal(employeeId, res.Value!.Id);
            Assert.True(res.IsSuccess);
            _employeeRepositoryMock.Verify(
                repo => repo.GetByIdAsync(employeeId, It.IsAny<CancellationToken>()),
                Times.Once);
        }
    }


}