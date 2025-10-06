using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop_DBFirst.Models.Tables
{
    public class WarehouseModel
    {
        public int Warehouse_id { get; set; }
        public string Title { get; set; }
        public string Address { get; set; }
    }
}
