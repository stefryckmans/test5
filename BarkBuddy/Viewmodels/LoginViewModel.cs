using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.Models;
using BarkBuddy.Services;
using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.DTOs.RequestDtos;

namespace BarkBuddy.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private IAccountService _accountService;
        public LoginViewModel(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [ObservableProperty]
        private string email;
        [ObservableProperty]
        private string password;
        [ObservableProperty]
        private ObservableCollection<FieldError> errors;

        [RelayCommand]
        private async void Login()
        {
            LoginResultDto result = await _accountService.LoginAsync(new LoginProfileDto { Email = Email, Password = Password });

            if (result.HasErrors)
            {
                Errors = new ObservableCollection<FieldError>(result.Errors);
                return;
            }

            await Shell.Current.GoToAsync("//HomePage");
        }

        [RelayCommand]
        private void GoToRegisterPage()
        {
            Shell.Current.GoToAsync("//RegisterPage");
        }
    }
}
