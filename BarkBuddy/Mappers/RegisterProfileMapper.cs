using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.DTOs.RequestDtos;
using ClassLibrary.Entities;
using BarkBuddy.Mappers;

namespace BarkBuddy.Mappers
{
    public class RegisterProfileMapper
    {
        public static RegisterProfileDto ToDto(User user)
        {
            return new RegisterProfileDto
            {
                User = UserMapper.ToDto(user),
            };
        }
    }
}
