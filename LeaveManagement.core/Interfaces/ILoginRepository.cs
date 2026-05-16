using LeaveManagement.core.Models;

namespace LeaveManagement.data.Interfaces
{
    public interface ILoginRepository
    {
        LoginModel ValidateUser(LoginModel model);
    }
}