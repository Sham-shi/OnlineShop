using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_DBFirst.Models.StoredProcedurs
{
    public class GetProductsTotalQuantityForTwoCategories
    {
        public string Category { get; set; }
        public int? Total_quantity { get; set; }
    }
}
