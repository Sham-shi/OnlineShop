using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop_DBFirst.Models.Tables
{
    public class OrderItemModel
    {
        public int Order_item_id { get; set; }
        public int Order_id { get; set; }
        public int Product_id { get; set; }
        public int? Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
