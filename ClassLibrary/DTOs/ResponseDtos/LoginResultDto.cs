using ClassLibrary.DTOs.CreateDtos;
using ClassLibrary.Entities;
using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.DTOs.ResponseDtos
{
    public class LoginResultDto
    {
        public UserDto? User { get; set; }
        public List<FieldError> Errors { get; set;  } = new List<FieldError>();

        public bool HasErrors => Errors.Any();
    }
}
