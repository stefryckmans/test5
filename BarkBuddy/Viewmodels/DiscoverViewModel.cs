    using BarkBuddy.Enums;
    using BarkBuddy.Models;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace BarkBuddy.ViewModels
    {
        public partial class DiscoverViewModel : ObservableObject
        {
            public ObservableCollection<Dog> VisibleDogCards { get; } = new ObservableCollection<Dog>();
            public DiscoverViewModel()
            {
                VisibleDogCards.Add(new Dog
                {
                    DogProfilePicture = "blackdutchshepard.jpg",
                    Name = "Buddy",
                    BirthDate = DateTime.Parse("2019-05-12"),
                    Breed = DogBreed.GoldenRetriever,
                    Gender = DogGender.Male,
                    Weight = 3000,
                    Size = DogSize.Medium,
                    Vaccinated = true,
                    Siblings = false,
                    Energy = 3,
                    FavoriteActivity = "Playing fetch",
                    GoodWithKids = false,
                    GoodWithAnimals = false,
                    DogBio = "Friendly and loves adventures!",
                    Traits = new List<string> { "Loyal", "Playful", "Friendly" }
                });
                VisibleDogCards.Add(new Dog
                {
                    DogProfilePicture = "blackdutchshepard.jpg",
                    Name = "Luna",
                    BirthDate = new DateTime(2020, 11, 3),
                    Breed = DogBreed.Beagle,
                    Gender = DogGender.Female,
                    Weight = 12.0,
                    Size = DogSize.Medium,
                    Vaccinated = true,
                    Siblings = true,
                    Energy = 5,
                    FavoriteActivity = "Chasing squirrels",
                    GoodWithKids = true,
                    GoodWithAnimals = true,
                    DogBio = "Curious and loves treats!",
                    Traits = new List<string> { "Curious", "Friendly", "Energetic" }
                });

                VisibleDogCards.Add(new Dog
                {
                    DogProfilePicture = "blackdutchshepard.jpg",
                    Name = "Max",
                    BirthDate = new DateTime(2018, 8, 21),
                    Breed = DogBreed.Bulldog,
                    Gender = DogGender.Male,
                    Weight = 25.0,
                    Size = DogSize.Medium,
                    Vaccinated = true,
                    Siblings = false, // false = no siblings
                    Energy = 2, // low energy
                    FavoriteActivity = "Napping",
                    GoodWithKids = true,
                    GoodWithAnimals = false,
                    DogBio = "Calm and loving lapdog.",
                    Traits = new List<string> { "Calm", "Affectionate", "Stubborn" }
                });
            }
        }
    }
