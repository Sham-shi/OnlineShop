using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_DBFirst.Models.Tables
{
    public class OrderStatusModel
    {
        public int Status_id { get; set; }
        public string Status_name { get; set; }
        public string Description { get; set; }
    }
}
