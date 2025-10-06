using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_DBFirst.Models.Views
{
    public class UsersByOrdersCount
    {
        public string Login { get; set; }
        public string First_name { get; set; }
        public string Last_name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime? Registration_date { get; set; }
        public int? Orders_count { get; set; }
    }
}
