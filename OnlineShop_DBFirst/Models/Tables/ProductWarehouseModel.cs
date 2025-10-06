using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop_DBFirst.Models.Tables
{
    public class ProductWarehouseModel
    {
        public int Product_id { get; set; }
        public int Warehouse_id { get; set; }
        public int Quantity { get; set; }
    }
}
