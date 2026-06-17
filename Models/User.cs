using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubApp.Models
{
    public class User
    {
        [Key]
        public int ID_user { get; set; }
        public string mail { get; set; }
        public DateTime registred { get; set; }
        public string full_name { get; set; }

        public ICollection<Subscription> Subscriptions { get; set; }
    }
}
