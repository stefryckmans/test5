using ClassLibrary.DTOs.ResponseDtos;
using BarkBuddyApi.Services.DogService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BarkBuddyApi.Mappers;
using ClassLibrary.DTOs.UpdateDtos;

namespace BarkBuddyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DogController : ControllerBase
    {
        private IDogService _dogService;

        public DogController(IDogService dogService)
        {
            _dogService = dogService;
        }

        [HttpPut("update")]
        public async Task<ActionResult> UpdateDog(DogDto dogDto)
        {
            try
            {
                await _dogService.UpdateDogAsync(dogDto);
                return NoContent();
            }
            catch(InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDog(int id)
        {
            try
            {
                await _dogService.DeleteDogAsync(id);
                return NoContent();
            }
            catch(InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
