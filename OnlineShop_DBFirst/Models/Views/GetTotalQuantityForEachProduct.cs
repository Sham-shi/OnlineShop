using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_DBFirst.Models.Views
{
    public class GetTotalQuantityForEachProduct
    {
        public string Category { get; set; }
        public string Product { get; set; }
        public int? Total_quantity { get; set; }
    }
}
