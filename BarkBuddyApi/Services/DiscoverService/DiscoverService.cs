using BarkBuddyApi.Data;
using BarkBuddyApi.Entities;
using BarkBuddyApi.Mappers;
using ClassLibrary.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BarkBuddyApi.Services.UserService;
using BarkBuddyApi.Services.DogService;
using ClassLibrary.DTOs.RequestDtos;

namespace BarkBuddyApi.Services.DiscoverService
{
    public class DiscoverService : IDiscoverService
    {
        private BarkBuddyDbContext _context;

        public DiscoverService(BarkBuddyDbContext context)
        {
            _context = context;
        }
        public async Task<List<DiscoverProfilesDto>> GetProfilesAsync(int maxProfiles)
        {
            var users = await _context.Users
                .Include(u => u.Dog)
                .Take(maxProfiles)
                .ToListAsync();

            return users.Select(DiscoverProfileMapper.ToDto).ToList();
        }
    }
}
