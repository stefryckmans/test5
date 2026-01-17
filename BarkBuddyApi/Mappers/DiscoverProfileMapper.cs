using ClassLibrary.DTOs.RequestDtos;
using ClassLibrary.Entities;

namespace BarkBuddyApi.Mappers
{
    public static class DiscoverProfileMapper
    {
        public static DiscoverProfilesDto ToDto(User user)
        {
            return new DiscoverProfilesDto
            {
                User = UserMapper.ToDto(user),
                Dog = DogMapper.ToDto(user.Dog)
            };
        }
    }
}
