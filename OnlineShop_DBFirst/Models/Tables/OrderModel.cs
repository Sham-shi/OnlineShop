using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop_DBFirst.Models.Tables
{
    public class OrderModel
    {
        public int Order_id { get; set; }
        public int User_id { get; set; }
        public DateTime? Order_date { get; set; }
        public decimal Total_amount { get; set; }
        public int Status_id { get; set; }
        public string Delivery_address { get; set; }
    }
}
