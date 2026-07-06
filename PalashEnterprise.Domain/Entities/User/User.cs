using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Domain.Entities.User
{
    public class Users
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string UserCode { get; set; } = "";
        public string Email { get; set; } = "";
        public string RoleId { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
