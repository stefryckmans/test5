using System.Net;
using ClassLibrary.DTOs.RequestDtos;
using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace BarkBuddy.Services
{
    public class AccountService : IAccountService
    {
        private HttpClient _httpClient;
        private const string _URI = "https://4r8f6qg8-7094.euw.devtunnels.ms/api/";
        private JsonSerializerOptions _serializerOptions;

        public AccountService()
        {
            _httpClient = new HttpClient();
            _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }
        public async Task <LoginResultDto> LoginAsync(LoginProfileDto loginProfileDto)
        {
            LoginResultDto result = new LoginResultDto();

            StringContent content = new StringContent(
                     JsonSerializer.Serialize(loginProfileDto, _serializerOptions),
                     Encoding.UTF8,
                     "application/json"
                );

            HttpResponseMessage response = await _httpClient.PostAsync(
                    new Uri(_URI + "Account/login"),
                    content
                );

            string responseData = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                return result = JsonSerializer.Deserialize<LoginResultDto>(responseData, _serializerOptions);
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return result = JsonSerializer.Deserialize<LoginResultDto>(responseData, _serializerOptions);
            }
            else
            {
                var unknownResult = new LoginResultDto();
                unknownResult.Errors.Add(new FieldError
                {
                    Field = "",
                    Message = $"Login failed: {response.ReasonPhrase}"
                });

                return unknownResult;
            }
        }

        public async Task<RegisterResultDto> RegisterAsync(RegisterProfileDto registerProfileDto)
        {
            RegisterResultDto result = new RegisterResultDto();

            StringContent content = new StringContent(
                     JsonSerializer.Serialize(registerProfileDto, _serializerOptions),
                     Encoding.UTF8,
                     "application/json"
                );

            HttpResponseMessage response = await _httpClient.PostAsync(
                    new Uri(_URI + "Account/register"),
                    content
                );

            string responseData = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                return result = JsonSerializer.Deserialize<RegisterResultDto>(responseData, _serializerOptions);
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return result = JsonSerializer.Deserialize<RegisterResultDto>(responseData, _serializerOptions);
            }
            else
            {
                var unknownResult = new RegisterResultDto();
                unknownResult.Errors = new List<FieldError>();

                unknownResult.Errors.Add(new FieldError
                {
                    Field = "",
                    Message = $"registration failed: {response.ReasonPhrase}"
                });

                return unknownResult;
            }
        }
    }
}
