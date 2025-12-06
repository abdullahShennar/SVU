using System;
using System.Collections.Generic;
using System.Text;

namespace SVU.Models
{
    public class UserData
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Otp { get; set; } = "";
        public string LoginPage { get; set; } = "/SVUIS/index.php";
        public string Program { get; set; } = "BAIT";
    }
}
