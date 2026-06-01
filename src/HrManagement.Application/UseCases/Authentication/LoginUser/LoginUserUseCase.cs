using HrManagement.Application.Dtos.Auth;
using HrManagement.Domain.Errors;
using HrManagement.Domain.Repositories;
using HrManagement.Domain.Services;
using HrManagement.Shared.Results;

namespace HrManagement.Application.UseCases.Authentication.LoginUser
{
    public class LoginUserUseCase : ILoginUserUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenGenerator _tokenGenerator;

        public LoginUserUseCase(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenGenerator tokenGenerator
        )
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<Result<AuthResponseDto>> ExecuteAsync(LoginUserInput input, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(input.Email, cancellationToken);
            if (user is null)
                return Result.Failure<AuthResponseDto>(DomainErrors.User.InvalidCredentials);

            if (!_passwordHasher.VerifyPassword(input.Password, user.PasswordHash))
                return Result.Failure<AuthResponseDto>(DomainErrors.User.InvalidCredentials);

            var token = _tokenGenerator.GenerateToken(user);
            return Result.Success(new AuthResponseDto
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(60)
            });
        }
    }
}
