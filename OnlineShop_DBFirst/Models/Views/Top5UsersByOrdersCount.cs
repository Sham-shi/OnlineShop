using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Linq.Mapping;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_DBFirst.Models.Views
{
    [Table (Name = "Top5_users_by_orders_count")]
    public class Top5UsersByOrdersCount
    {
        [Column]
        public string Login { get; set; }

        [Column]
        public string First_name { get; set; }

        [Column]
        public string Last_name { get; set; }

        [Column]
        public string Email { get; set; }

        [Column]
        public string Phone { get; set; }

        [Column(CanBeNull = true)]
        public DateTime Registration_date { get; set; }

        [Column]
        public int? Orders_count { get; set; }
    }
}
