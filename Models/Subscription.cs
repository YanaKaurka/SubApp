using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubApp.Models
{
    public class Subscription
    {
        [Key]
        public int ID_sub { get; set; }

        // Внешние ключи
        public int ID_user { get; set; }
        public int ID_plan { get; set; }

        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public string status { get; set; }
        public int ID_payment { get; set; }

        // Навигационные свойства
        public User User { get; set; }
        public Plan Plan { get; set; }
    }
}
