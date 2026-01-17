using ClassLibrary.Entities;
using ClassLibrary.DTOs.ResponseDtos;
using System.ComponentModel;

namespace BarkBuddyApi.Services.UserService
{
    public interface IUserService
    {
        Task<User?> CreateUserAsync(UserDto user);
        Task UpdateUserAsync(UserDto user);
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task DeleteUserAsync(int id);
    }
}
