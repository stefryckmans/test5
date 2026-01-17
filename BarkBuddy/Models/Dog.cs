using BarkBuddy.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarkBuddy.Models
{
    public partial class Dog : ObservableObject
    {
        [ObservableProperty]
        private string dogProfilePicture;
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public DogBreed Breed { get; set; }
        public DogGender Gender { get; set; }
        public double Weight { get; set; }
        public DogSize Size { get; set; }
        public bool Vaccinated { get; set; }
        public bool Siblings { get; set; }
        public int Energy { get; set; } = 1;
        public string FavoriteActivity { get; set; }
        public bool GoodWithKids { get; set; }
        public bool GoodWithAnimals { get; set; }
        public string DogBio { get; set; }
        public List<string> Traits { get; set; }
    }
}
