using BarkBuddyApi.Services.UserService;
using BarkBuddyApi.Data;
using ClassLibrary.Entities;
using ClassLibrary.DTOs.ResponseDtos;
using Microsoft.EntityFrameworkCore;
using BarkBuddyApi.Mappers;

namespace BarkBuddyApi.Services.UserService
{
    public class UserService : IUserService
    {
        private BarkBuddyDbContext _context;
        public UserService(BarkBuddyDbContext context)
        {
            _context = context;
        }

        public async Task<User?> CreateUserAsync(UserDto user)
        {
            var userEntity = UserMapper.ToEntity(user);
            _context.Users.Add(userEntity);
            await _context.SaveChangesAsync();
            return userEntity;
        }

        public async Task DeleteUserAsync(int id)
        {
            User? user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                throw new InvalidOperationException("Couldn't find user");
            }
    
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Dog)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Dog)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task UpdateUserAsync(UserDto userDto)
        {
            _context.Users.Update(UserMapper.ToEntity(userDto));
            await _context.SaveChangesAsync();
        }
    }
}
