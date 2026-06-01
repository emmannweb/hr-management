namespace HrManagement.Application.UseCases.Authentication.LoginUser
{
    public class LoginUserInput
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
