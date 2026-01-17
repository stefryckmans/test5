using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.DTOs.RequestDtos;
using ClassLibrary.DTOs.ResponseDtos;

namespace BarkBuddy.Services
{
    public interface IAccountService
    {
        Task<LoginResultDto> LoginAsync(LoginProfileDto loginProfileDto);
        Task<RegisterResultDto> RegisterAsync(RegisterProfileDto registerProfileDto);
    }
}
