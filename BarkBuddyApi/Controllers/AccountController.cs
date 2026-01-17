using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BarkBuddyApi.Entities;
using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.DTOs.RequestDtos;
using BarkBuddyApi.Services.AccountService;
using Microsoft.AspNetCore.Identity;
using BarkBuddyApi.Mappers;

namespace BarkBuddyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        /// <summary>
        /// Creates a new user profile
        /// </summary>
        /// 
        /// <returns>A newly created user</returns>
        /// <response code="201">Returns the succesfully created account</response>
        /// <response code="409"></response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(RegisterResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(RegisterResultDto), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<RegisterResultDto>> Register(RegisterProfileDto registerProfileDto)
        {
            var registerResult = new RegisterResultDto();
            registerResult = await _accountService.RegisterAsync(registerProfileDto);

            if (registerResult.HasErrors)
            {
                return BadRequest(registerResult);
            }

            return Ok(registerResult);
        }

        /// <summary>
        /// Authentication for user login
        /// </summary>
        /// <param name="loginProfileDto"></param>
        /// <returns>The user logged in</returns>
        /// <remarks>
        /// Sample request:
        /// 
        ///     POST /api/Account/Login
        ///     {
        ///         "Email": "EmailExample@gmail.com",
        ///         "Password": "ExamplePassword"
        ///     }
        /// 
        /// </remarks>
        /// <response code="200">Returns the user that succesfully logged in</response>
        /// <response code="404">If no login credentials are found</response>
        [ProducesResponseType(typeof(LoginResultDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(LoginResultDto), StatusCodes.Status400BadRequest)]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResultDto>> Login(LoginProfileDto loginProfileDto)
        {
            var loginResult = new LoginResultDto();
            loginResult = await _accountService.LoginAsync(loginProfileDto);

            if (loginResult.HasErrors)
            {
                return BadRequest(loginResult);
            }

            return Ok(loginResult);
        }
    }
}
