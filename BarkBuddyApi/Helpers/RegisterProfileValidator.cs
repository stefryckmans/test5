using BarkBuddyApi.Data;
using ClassLibrary.DTOs.RequestDtos;
using ClassLibrary.Enums;
using ClassLibrary.Models;
using System.Drawing;
using System.Reflection;
using System.Text.RegularExpressions;

namespace BarkBuddyApi.Helpers
{
    public static class RegisterProfileValidator
    {
        public static List<FieldError> Validate(RegisterProfileDto dto)
        {
            var errors = new List<FieldError>();

            if (dto.User == null)
            {
                errors.Add(new FieldError { Field = "User", Message = "User information is required" });
                return errors;
            }

            var user = dto.User;


            // FirstName
            if (string.IsNullOrWhiteSpace(user.FirstName))
                errors.Add(Field("User.FirstName", "First name is required"));
            else if (user.FirstName.Length > 50)
                errors.Add(Field("User.FirstName", "First name may not exceed 50 characters"));

            // LastName
            if (string.IsNullOrWhiteSpace(user.LastName))
                errors.Add(Field("User.LastName", "Last name is required"));
            else if (user.LastName.Length > 100)
                errors.Add(Field("User.LastName", "Last name may not exceed 100 characters"));

            // Email
            if (string.IsNullOrWhiteSpace(user.Email))
                errors.Add(Field("User.Email", "Email is required"));
            else if (user.Email.Length > 100)
                errors.Add(Field("User.Email", "Email may not exceed 100 characters"));
            else
            {
                try { var _ = new System.Net.Mail.MailAddress(user.Email); }
                catch
                {
                    errors.Add(Field("User.Email", "Invalid email format"));
                }
            }

            // Password
            if (string.IsNullOrWhiteSpace(user.Password))
                errors.Add(Field("User.Password", "Password is required"));
            else
            {
                if (user.Password.Length < 6)
                    errors.Add(Field("User.Password", "Password must be at least 6 characters long"));
                else if (!Regex.IsMatch(user.Password, @"(?=.*[a-z])"))
                    errors.Add(Field("User.Password", "Password must contain a lowercase letter"));
                else if (!Regex.IsMatch(user.Password, @"(?=.*[A-Z])"))
                    errors.Add(Field("User.Password", "Password must contain an uppercase letter"));
                else if (!Regex.IsMatch(user.Password, @"(?=.*\d)"))
                    errors.Add(Field("User.Password", "Password must contain a number"));
            }

            // ProfilePictureUrl
            if (string.IsNullOrWhiteSpace(user.ProfilePictureUrl))
                errors.Add(Field("User.ProfilePictureUrl", "Profile picture is required"));
            else if (user.ProfilePictureUrl.Length > 255)
                errors.Add(Field("User.ProfilePictureUrl", "Profile picture URL may not exceed 255 characters"));

            // BirthDate
            if (user.BirthDate == default)
                errors.Add(Field("User.BirthDate", "Birth date is required"));

            // Location
            if (string.IsNullOrWhiteSpace(user.Location))
                errors.Add(Field("User.Location", "Location is required"));

            if (user.Dog == null)
            {
                errors.Add(Field("User.Dog", "Dog information is required"));
                return errors;
            }

            var dog = user.Dog;

            // DogProfilePicture
            if (string.IsNullOrWhiteSpace(dog.DogProfilePicture))
                errors.Add(Field("User.Dog.DogProfilePicture", "Dog profile picture is required"));
            else if (dog.DogProfilePicture.Length > 255)
                errors.Add(Field("User.Dog.DogProfilePicture", "Dog profile picture URL may not exceed 255 characters"));

            // Dog Name
            if (string.IsNullOrWhiteSpace(dog.Name))
                errors.Add(Field("User.Dog.Name", "Dog name is required"));
            else if (dog.Name.Length > 50)
                errors.Add(Field("User.Dog.Name", "Dog name may not exceed 50 characters"));

            // Dog BirthDate
            if (dog.BirthDate == default)
                errors.Add(Field("User.Dog.BirthDate", "Dog birth date is required"));

            // Enums / required ints
            if (dog.Breed <= 0)
                errors.Add(Field("User.Dog.Breed", "Dog breed is required"));

            if (dog.Gender <= 0)
                errors.Add(Field("User.Dog.Gender", "Dog gender is required"));

            if (dog.Size <= 0)
                errors.Add(Field("User.Dog.Size", "Dog size is required"));

            if (dog.Weight <= 0)
                errors.Add(Field("User.Dog.Weight", "Dog weight must be greater than 0"));

            // Energy
            if (dog.Energy < 1 || dog.Energy > 5)
                errors.Add(Field("User.Dog.Energy", "Energy must be between 1 and 5"));

            // FavoriteActivity
            if (!string.IsNullOrWhiteSpace(dog.FavoriteActivity) && dog.FavoriteActivity.Length > 100)
                errors.Add(Field("User.Dog.FavoriteActivity", "Favorite activity may not exceed 100 characters"));

            // DogBio
            if (!string.IsNullOrWhiteSpace(dog.DogBio) && dog.DogBio.Length > 1000)
                errors.Add(Field("User.Dog.DogBio", "Dog bio may not exceed 1000 characters"));

            // Traits
            if (dog.Traits != null && string.Join(",", dog.Traits).Length > 500)
                errors.Add(Field("User.Dog.Traits", "Dog traits may not exceed 500 characters"));

            return errors;
        }

        private static FieldError Field(string field, string message)
            => new FieldError { Field = field, Message = message };
    }
}
