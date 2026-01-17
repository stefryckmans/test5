using ClassLibrary.DTOs;
using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.Entities;

namespace BarkBuddy.Mappers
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
                ProfilePictureUrl = dto.ProfilePictureUrl,
                BirthDate = dto.BirthDate,
                Location = dto.Location,
                Bio = dto.Bio,
                Dog = DogMapper.ToEntity(dto.Dog)
            };
        }
    }
}
