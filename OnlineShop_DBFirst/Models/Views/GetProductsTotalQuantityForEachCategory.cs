using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Linq.Mapping;

namespace OnlineShop_DBFirst.Models.Views
{
    public class GetProductsTotalQuantityForEachCategory
    {
        public string Category { get; set; }
        public int? Total_quantity { get; set; }
    }
}
