using ClassLibrary.Entities;
using ClassLibrary.DTOs.ResponseDtos;

namespace BarkBuddyApi.Mappers
{
    public static class LoginProfileMapper
    {
        public static LoginResultDto ToLoginResultDto(User user)
        {
            return new LoginResultDto
            {
                User = UserMapper.ToDto(user)
            };
        }

        public static User ToEntity(UserDto dto)
        {
            return new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                ProfilePictureUrl = dto.ProfilePictureUrl,
                BirthDate = dto.BirthDate,
                Location = dto.Location,
                Bio = dto.Bio,
                Dog = DogMapper.ToEntity(dto.Dog)
            };
        }
    }
}
