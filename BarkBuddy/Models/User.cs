using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarkBuddy.Models
{
    public class User : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public void RaiseEventPropChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _firstName;
        public string FirstName 
        {
            get => _firstName;
            set 
            { 
                _firstName = value;
                RaiseEventPropChanged(nameof(FirstName));
            }     
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                RaiseEventPropChanged(nameof(LastName));
            }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                RaiseEventPropChanged(nameof(Email));
            }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                RaiseEventPropChanged(nameof(Password));
            }
        }

        private string _profilePictureUrl;
        public string ProfilePictureUrl
        {
            get => _profilePictureUrl;
            set
            {
                _profilePictureUrl = value;
                RaiseEventPropChanged(nameof(ProfilePictureUrl));
            }
        }

        private string _birthDate;
        public string BirthDate
        {
            get => _birthDate;
            set
            {
                _birthDate = value;
                RaiseEventPropChanged(nameof(BirthDate));
            }
        }

        private string _location;
        public string Location
        {
            get => _location;
            set
            {
                _location = value;
                RaiseEventPropChanged(nameof(Location));
            }
        }

        private string _bio;
        public string Bio
        {
            get => _bio;
            set
            {
                _bio = value;
                RaiseEventPropChanged(nameof(Bio));
            }
        }

    }
}
