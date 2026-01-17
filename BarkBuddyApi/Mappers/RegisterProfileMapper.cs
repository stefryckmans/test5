using ClassLibrary.DTOs;
using ClassLibrary.Entities;
using ClassLibrary.DTOs.CreateDtos;
using ClassLibrary.DTOs.RequestDtos;
using ClassLibrary.DTOs.ResponseDtos;

namespace BarkBuddyApi.Mappers
{
    public static class RegisterProfileMapper
    {

        public static RegisterResultDto ToRegisterResultDto(User user)
        {
            return new RegisterResultDto
            {
                User = user
            };
        }
        public static User ToEntity(RegisterProfileDto dto)
        {
            return new User
            {
                FirstName = dto.User.FirstName,
                LastName = dto.User.LastName,
                Email = dto.User.Email,
                Password = dto.User.Password,
                ProfilePictureUrl = dto.User.ProfilePictureUrl,
                BirthDate = dto.User.BirthDate,
                Location = dto.User.Location,
                Bio = dto.User.Bio,
                Dog = DogMapper.ToEntity(dto.User.Dog)
            };
        }

        public static RegisterProfileDto ToDto(User user)
        {
            return new RegisterProfileDto
            {
                User = UserMapper.ToDto(user),
            };
        }
    }
}
