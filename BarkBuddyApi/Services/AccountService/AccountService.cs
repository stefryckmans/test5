using BarkBuddyApi.Data;
using BarkBuddyApi.Mappers;
using BarkBuddyApi.Services.DogService;
using BarkBuddyApi.Services.UserService;
using ClassLibrary.DTOs.RequestDtos;
using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.Models;
using ClassLibrary.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Drawing;
using System.Reflection;
using System.Text.RegularExpressions;
using BarkBuddyApi.Helpers;

namespace BarkBuddyApi.Services.AccountService
{
    public class AccountService : IAccountService
    {
        private IUserService _userService;
        private IDogService _dogService;

        public AccountService(IUserService userService, IDogService dogService)
        {
            _userService = userService;
            _dogService = dogService;
        }

        public async Task<RegisterResultDto> RegisterAsync(RegisterProfileDto registerProfileDto)
        {
            RegisterResultDto registerResult = new RegisterResultDto();
            var user = await _userService.GetUserByEmailAsync(registerProfileDto.User.Email);
            if (user != null)
            {
                registerResult.Errors.Add(new FieldError
                {
                    Field = "",
                    Message = "User already exists with this email"
                });
            }

            registerResult.Errors = RegisterProfileValidator.Validate(registerProfileDto);

            if (registerResult.HasErrors)
            {
                return registerResult;
            }

            user = await _userService.CreateUserAsync(registerProfileDto.User);
            return RegisterProfileMapper.ToRegisterResultDto(user);
        }

        public async Task<LoginResultDto> LoginAsync(LoginProfileDto loginProfileDto)
        {
            var loginResult = new LoginResultDto();
            if (loginProfileDto.Email == null || loginProfileDto.Password == null)
            {
                loginResult.Errors.Add(new FieldError
                {
                    Field = "",
                    Message = "All fields are required"
                });
                return loginResult;
            }

            User? user = await _userService.GetUserByEmailAsync(loginProfileDto.Email);
            if (user == null)
            {
                loginResult.Errors.Add(new FieldError
                {
                    Field = "Email",
                    Message = "Cannot find user with this email"
                });

                return loginResult;
            }
            else if(user.Password != loginProfileDto.Password)
            {
                loginResult.Errors.Add(new FieldError
                {
                    Field = "Password",
                    Message = "Password is not correct"
                });

                return loginResult;
            }

            loginResult = LoginProfileMapper.ToLoginResultDto(user);
            return loginResult;
        }
    }
}
