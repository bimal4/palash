using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.DTOs.User
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string UserCode { get; set; } = "";
        public string Email { get; set; } = "";
        public string RoleId { get; set; } = "";
    }
}
