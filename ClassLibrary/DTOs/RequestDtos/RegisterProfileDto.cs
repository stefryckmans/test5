using ClassLibrary.DTOs.CreateDtos;
using ClassLibrary.DTOs.ResponseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.DTOs.RequestDtos
{
    public class RegisterProfileDto
    {
        public UserDto User { get; set; }
    }
}
