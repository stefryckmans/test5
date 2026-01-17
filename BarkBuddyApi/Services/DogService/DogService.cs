using BarkBuddyApi.Data;
using BarkBuddyApi.Entities;
using BarkBuddyApi.Mappers;
using ClassLibrary.DTOs.ResponseDtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BarkBuddyApi.Services.DogService
{
    public class DogService : IDogService
    {
        private BarkBuddyDbContext _context;

        public DogService(BarkBuddyDbContext context)
        {
            _context = context;
        }

        public async Task DeleteDogAsync(int id)
        {
            var dog = await _context.Dogs.FindAsync(id);
            if (dog == null) 
            {
                throw new InvalidOperationException("Couldn't  find dog data");                
            }

            _context.Dogs.Remove(dog);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateDogAsync(DogDto dogDto)
        {
            var dog = await _context.Dogs.FindAsync(dogDto);
            if (dog == null)
            {
                throw new InvalidOperationException("Couldn't find dog data");
            }

            dog = DogMapper.ToEntity(dogDto);
            await _context.SaveChangesAsync();
        }
    }
}
