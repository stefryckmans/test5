using ClassLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.DTOs.RequestDtos
{
    public class UserProfileDto
    {
        public User? User { get; set; }
        public Dog? Dog { get; set; }
    }
}
