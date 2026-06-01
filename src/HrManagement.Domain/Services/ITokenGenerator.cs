using HrManagement.Domain.Entities;

namespace HrManagement.Domain.Services
{
    public interface ITokenGenerator
    {
        string GenerateToken(User user);
    }
}
