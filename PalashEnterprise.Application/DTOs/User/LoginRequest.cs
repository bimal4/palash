using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.DTOs.User
{
    public class LoginRequest
    {
        public string UserCode { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
