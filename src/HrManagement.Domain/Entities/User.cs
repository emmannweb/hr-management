using HrManagement.Shared.Results;
using HrManagement.Shared.Helper;


namespace HrManagement.Domain.Entities
{
    public class User : Entity<Guid>
    {
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string Role { get; private set; }

        private User() : base(Guid.NewGuid()) { }

        private User(string email, string passwordHash, string role) : base(Guid.NewGuid())
        {
            Email = email;
            PasswordHash = passwordHash;
            Role = string.IsNullOrWhiteSpace(role) ? "User" : role;
        }

        public static Result<User> Create(string email, string passwordHash, string? role = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Result.Failure<User>(Domain.Errors.DomainErrors.User.EmailIsRequired);

            if (!Validations.IsValidEmail(email))
                return Result.Failure<User>(Domain.Errors.DomainErrors.User.EmailIsInvalid);

            if (string.IsNullOrWhiteSpace(passwordHash))
                return Result.Failure<User>(Domain.Errors.DomainErrors.User.PasswordHashIsRequired);

            return Result.Success(new User(email.Trim().ToLowerInvariant(), passwordHash, role ?? "User"));
        }
    }
}
