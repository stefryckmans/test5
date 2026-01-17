
using ClassLibrary.DTOs.RequestDtos;
using ClassLibrary.DTOs.ResponseDtos;

namespace BarkBuddyApi.Services.AccountService
{
    public interface IAccountService
    {
        Task<RegisterResultDto> RegisterAsync(RegisterProfileDto registerProfileDto);
        Task<LoginResultDto> LoginAsync(LoginProfileDto loginProfileDto);
    }
}
