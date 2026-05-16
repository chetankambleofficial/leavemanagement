using LeaveManagement.core.Models;

namespace LeaveManagement.core.Interfaces
{
    public interface ILoginService
    {
        LoginModel Login(LoginModel model);
    }
}