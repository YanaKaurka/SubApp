using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubApp.Models
{
    public class Plan
    {
        [Key]
        public int ID_Plan { get; set; }
        public string name { get; set; }
        public decimal price_month { get; set; }
        public int trial_days { get; set; }
        public decimal price_year { get; set; }

        public ICollection<Subscription> Subscriptions { get; set; }
    }
}
