using ClassLibrary.DTOs.ResponseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.DTOs.RequestDtos
{
    public class DiscoverProfilesDto
    {
        public UserDto User { get; set; }
        public DogDto Dog { get; set; }

        /*
            Add more fields later (filtering) 
         */
    }   
}
