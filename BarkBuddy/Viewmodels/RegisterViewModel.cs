using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BarkBuddy.Views.Register;
using BarkBuddy.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Media;
using System.Collections.ObjectModel;
using BarkBuddy.Enums;
using BarkBuddy.Services;
using ClassLibrary.Models;
using ClassLibrary.DTOs.ResponseDtos;
using ClassLibrary.DTOs.RequestDtos;




namespace BarkBuddy.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private IAccountService _accountService;


        [ObservableProperty]
        private string email;
        [ObservableProperty]
        private string password;
        [ObservableProperty]
        private string firstName;
        [ObservableProperty]
        private string lastName;
        [ObservableProperty]
        private string profilePictureUrl;
        [ObservableProperty]
        private DateTime birthDate;
        [ObservableProperty]
        private string location;
        [ObservableProperty]
        private string bio;
        [ObservableProperty]
        private string dogProfilePicture;
        [ObservableProperty]
        private string dogName;
        [ObservableProperty]
        private DateTime dogBirthDate;
        [ObservableProperty]
        private DogBreed dogBreed;
        [ObservableProperty]
        private DogGender dogGender;
        [ObservableProperty]
        private DogSize dogSize;

        public List<DogBreed> DogBreeds { get; } = Enum.GetValues(typeof(DogBreed)).Cast<DogBreed>().ToList();
        public List<DogGender> DogGenders { get; } = Enum.GetValues(typeof(DogGender)).Cast<DogGender>().ToList();
        public List<DogSize> DogSizes { get; } = Enum.GetValues(typeof(DogSize)).Cast<DogSize>().ToList();

        [ObservableProperty]
        private double dogWeight;
        [ObservableProperty]
        private bool dogVaccinated;
        [ObservableProperty]
        private bool dogSiblings;

        [ObservableProperty]
        private int dogEnergy;

        [ObservableProperty]
        private string dogFavorityActivity;
        [ObservableProperty]
        private bool dogGoodWithKids;
        [ObservableProperty]
        private bool dogGoodWithAnimals;
        [ObservableProperty]
        private string dogBio;
        [ObservableProperty]
        private List<string> dogTraits;



        [ObservableProperty]
        private ObservableCollection<FieldError> errors;

        [ObservableProperty]
        private ImageSource profilePicturePath;

        [ObservableProperty]
        private ImageSource dogPicturePath;

        [ObservableProperty]
        private View activeView;

        [ObservableProperty]
        private Dictionary<string, View> views;

        [ObservableProperty]
        private int stepCount;

        public bool CanGoBack => stepCount > 1;
        public bool CanGoNext => stepCount < 7;


        public RegisterViewModel(IAccountService accountService)
        {
            _accountService = accountService;

            Views = new Dictionary<string, View>()
            {
                { "Step1", new RegisterStep1View() },
                { "Step2", new RegisterStep2View() },
                { "Step3", new RegisterStep3View() },
                { "Step4", new RegisterStep4View() },
                { "Step5", new RegisterStep5View() },
                { "Step6", new RegisterStep6View() },
                { "Step7", new RegisterStep7View() }
            };

            foreach (var kvp in Views)
            {
                kvp.Value.BindingContext = this;
            }

            stepCount = 1;
            ActiveView = Views["Step" + stepCount];

            OnPropertyChanged(nameof(CanGoBack));
            OnPropertyChanged(nameof(CanGoNext));
        }

        [RelayCommand]
        private void Next()
        {

            if (stepCount < 7)
            {
                stepCount++;
                ActiveView = Views["Step" + stepCount];

                OnPropertyChanged(nameof(CanGoBack));
                OnPropertyChanged(nameof(CanGoNext));
            }
        }

        [RelayCommand]
        private void Back()
        {
            if (stepCount > 1)
            {
                stepCount--;
                ActiveView = Views["Step" + stepCount];

                OnPropertyChanged(nameof(CanGoBack));
                OnPropertyChanged(nameof(CanGoNext));
            }
        }

        [RelayCommand]
        private async void ChooseUserPicture()
        {
            FileResult? photo = await MediaPicker.Default.PickPhotoAsync();

            if (photo != null)
            {
                try
                {
                    string localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);

                    using var sourceStream = await photo.OpenReadAsync();
                    using var localFileStream = File.OpenWrite(localFilePath);
                    await sourceStream.CopyToAsync(localFileStream);

                    ProfilePictureUrl = photo.FileName;

                    ProfilePicturePath = ImageSource.FromFile(localFilePath);
                }
                catch (Exception ex)
                {
                    Errors.Add(new FieldError
                    {
                        Field = "",
                        Message = $"Wasn't able to succesfully select a picture"
                    });

                    ProfilePictureUrl = string.Empty;
                    ProfilePicturePath = ImageSource.FromFile(string.Empty);
                }
            }
        }

        [RelayCommand]
        private async void ChooseDogPicture()
        {
            FileResult? photo = await MediaPicker.Default.PickPhotoAsync();

            if (photo != null)
            {
                try
                {
                    string localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);

                    using var sourceStream = await photo.OpenReadAsync();
                    using var localFileStream = File.OpenWrite(localFilePath);
                    await sourceStream.CopyToAsync(localFileStream);

                    DogProfilePicture = photo.FileName;

                    DogPicturePath = ImageSource.FromFile(localFilePath);
                }
                catch (Exception ex)
                {
                    Errors.Add(new FieldError
                    {
                        Field = "",
                        Message = $"Wasn't able to succesfully select a picture"
                    });

                    DogProfilePicture = string.Empty;
                    DogPicturePath = ImageSource.FromFile(string.Empty);
                }
            }
        }

        [RelayCommand]
        private async void GoToHomePage()
        {
            RegisterProfileDto registerDto = new RegisterProfileDto()
            {
                User = new UserDto
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    Email = Email,
                    Password = Password,
                    ProfilePictureUrl = ProfilePictureUrl,
                    BirthDate = BirthDate,
                    Location = Location,
                    Bio = Bio,
                    Dog = new DogDto
                    {
                        DogProfilePicture = DogProfilePicture,
                        Name = DogName,
                        BirthDate = DogBirthDate,
                        Breed = (int)DogBreed,
                        Gender = (int)DogGender,
                        Weight = DogWeight,
                        Size = (int)DogSize,
                        Vaccinated = DogVaccinated,
                        Siblings = DogSiblings,
                        Energy = DogEnergy,
                        FavoriteActivity = dogFavorityActivity,
                        GoodWithKids = DogGoodWithKids,
                        GoodWithAnimals = dogGoodWithAnimals,
                        DogBio = DogBio,
                        Traits = DogTraits
                    }
                }
            };

            RegisterResultDto result = await _accountService.RegisterAsync(registerDto);

            if (result.HasErrors)
            {
                Errors = new ObservableCollection<FieldError>(result.Errors);
                return;
            }

            await Shell.Current.GoToAsync("//HomePage", true);
        }


        [RelayCommand]
        private void GoToLoginPage()
        {
            Shell.Current.GoToAsync("//LoginPage", true);
        }
    }
}
