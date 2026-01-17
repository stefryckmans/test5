using BarkBuddyApi.Entities;
using ClassLibrary.DTOs;
using ClassLibrary.DTOs.RequestDtos;

namespace BarkBuddyApi.Services.DiscoverService
{
    public interface IDiscoverService
    {
        Task<List<DiscoverProfilesDto>> GetProfilesAsync(int maxProfiles);
    }
}
