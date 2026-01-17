using BarkBuddyApi.Entities;
using ClassLibrary.DTOs.ResponseDtos;

namespace BarkBuddyApi.Services.DogService
{
    public interface IDogService
    {
        Task UpdateDogAsync(DogDto dog);
        Task DeleteDogAsync(int id);
    }
}
