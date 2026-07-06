using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PalashEnterprise.Domain.Entities.User;
namespace PalashEnterprise.Application.DTOs.User
{
    public class LoginResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        public UserDto? User { get; set; }
    }
}
