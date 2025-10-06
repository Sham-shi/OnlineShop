using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_DBFirst.Models.StoredProcedurs
{
    public class OrdersByUserAndDateRange
    {
        public string Last_name { get; set; }
        public string First_name { get; set; }
        public DateTime? Order_date { get; set; }
        public decimal? Total_amount { get; set; }
        public string Delivery_address { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
    }
}
