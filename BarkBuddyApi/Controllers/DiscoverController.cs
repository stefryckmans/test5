using BarkBuddyApi.Services.DiscoverService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BarkBuddyApi.Entities;
using ClassLibrary.DTOs.RequestDtos;

namespace BarkBuddyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class DiscoverController : ControllerBase
    {
        private IDiscoverService _discoverService;
        private int _maxProfiles = 3;

        public DiscoverController(IDiscoverService discoverService)
        {
            _discoverService = discoverService;
        }

        [HttpGet("Profiles")]
        public async Task<ActionResult<List<DiscoverProfilesDto>>> GetProfiles()
        {
            var result = await _discoverService.GetProfilesAsync(_maxProfiles);
            return Ok(result);
        }
    }
}
