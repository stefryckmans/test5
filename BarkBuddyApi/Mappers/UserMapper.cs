using BarkBuddyApi.Mappers;
using ClassLibrary.DTOs;
using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.Entities;

namespace BarkBuddyApi.Mappers
{
    public class UserMapper
    {
        public static UserDto ToDto(User user)
        {
            return new UserDto
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                ProfilePictureUrl = user.ProfilePictureUrl,
                BirthDate = user.BirthDate,
                Location = user.Location,
                Bio = user.Bio,
                Dog = DogMapper.ToDto(user.Dog)
            };
        }
        public static User ToEntity(UserDto dto)
        {
            return new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Password = dto.Password,
                Email = dto.Email,
                ProfilePictureUrl = dto.ProfilePictureUrl,
                BirthDate = dto.BirthDate,
                Location = dto.Location,
                Bio = dto.Bio,
                Dog = DogMapper.ToEntity(dto.Dog)
            };
        }
    }
}
