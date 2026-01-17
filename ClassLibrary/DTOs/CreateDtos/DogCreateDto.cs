using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.DTOs.CreateDtos
{
    public class DogCreateDto
    {
        public string DogProfilePicture { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public int Breed { get; set; }
        public int Gender { get; set; }
        public int Size { get; set; }
        public double Weight { get; set; }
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
