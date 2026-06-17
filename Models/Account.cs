using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubApp.Models
{
    public class Account
    {
        [Key]
        public int ID_account { get; set; }

        public string Login { get; set; }
        public string Password { get; set; }

        public string Role { get; set; }
    }
}
