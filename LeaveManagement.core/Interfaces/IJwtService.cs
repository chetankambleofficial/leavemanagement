using LeaveManagement.core.Models;

namespace LeaveManagement.core.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(LoginModel model);
    }
}