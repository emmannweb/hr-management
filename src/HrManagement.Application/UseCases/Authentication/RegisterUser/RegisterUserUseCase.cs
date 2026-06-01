using HrManagement.Domain.Entities;
using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Domain.Services;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Authentication.RegisterUser
{
    public class RegisterUserUseCase : IRegisterUserUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;


        public RegisterUserUseCase(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher
        )
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<Guid>> ExecuteAsync(RegisterUserInput input, CancellationToken cancellationToken)
        {
            if (await _userRepository.ExistsByEmailAsync(input.Email, cancellationToken))
                return Result.Failure<Guid>(DomainErrors.User.EmailAlreadyInUse);

            var passwordHash = _passwordHasher.HashPassword(input.Password);
            var userResult = User.Create(input.Email, passwordHash, input.Role);

            if (userResult.IsFailure)
                return Result.Failure<Guid>(userResult.Error);

            await _userRepository.AddAsync(userResult.Value, cancellationToken);

            return Result.Success(userResult.Value.Id);

        }
    }
}
