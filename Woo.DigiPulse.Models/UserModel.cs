using System;
using System.Collections.Generic;
using System.Text;

namespace Woo.DigiPulse.Models
{
    public class UserModel
    {
        public string UserName { get; set; } = "admin";
        public string Password { get; set; } = "123456789";
        public string RealName { get; set; }
        public string EmployNum { get; set; }
        public string PhoneNumber { get; set; }
    }
}
