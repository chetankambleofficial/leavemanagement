using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;
using LeaveManagement.data.Interfaces;

namespace LeaveManagement.core.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _repository;

        public LoginService(ILoginRepository repository)
        {
            _repository = repository;
        }

        public LoginModel Login(LoginModel model)
        {
            return _repository.ValidateUser(model);
        }
    }
}