using LibraryManagementSystem.Dto;

namespace LibraryManagementSystem.Services
{
    public interface IUserService
    {
       Task<string> RegisterUser(RegisterDto dto);
        Task<object> Login(LoginDto dto);
    }
}
