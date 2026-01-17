using System.Drawing;
using System.Reflection;
using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.Entities;

namespace BarkBuddyApi.Mappers
{
    public static class DogMapper
    {
        public static DogDto ToDto(Dog dog)
        {
            return new DogDto
            {
                DogProfilePicture = dog.DogProfilePicture,
                Name = dog.Name,
                BirthDate = dog.BirthDate,
                Breed = (int)dog.Breed,
                Gender = (int)dog.Gender,
                Weight = dog.Weight,
                Size = (int)dog.Size,
                Vaccinated = dog.Vaccinated,
                Siblings = dog.Siblings,
                Energy = dog.Energy,
                FavoriteActivity = dog.FavoriteActivity,
                GoodWithKids = dog.GoodWithKids,
                GoodWithAnimals = dog.GoodWithAnimals,
                DogBio = dog.DogBio,
                Traits = dog.Traits.Split(',').ToList()
            };
        }

        public static Dog ToEntity(DogDto dogDto)
        {
            return new Dog
            {
                DogProfilePicture = dogDto.DogProfilePicture,
                Name = dogDto.Name,
                BirthDate = dogDto.BirthDate,
                Breed = dogDto.Breed,
                Gender = dogDto.Gender,
                Weight = dogDto.Weight,
                Size = dogDto.Size,
                Vaccinated = dogDto.Vaccinated,
                Siblings = dogDto.Siblings,
                Energy = dogDto.Energy,
                FavoriteActivity = dogDto.FavoriteActivity,
                GoodWithKids = dogDto.GoodWithKids,
                GoodWithAnimals = dogDto.GoodWithAnimals,
                DogBio = dogDto.DogBio,
                Traits = string.Join(",", dogDto.Traits)
            };
        }
    }
}
