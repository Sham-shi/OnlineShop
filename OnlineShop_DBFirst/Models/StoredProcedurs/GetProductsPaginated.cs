using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_DBFirst.Models.StoredProcedurs
{
    public class GetProductsPaginated
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int? Total_quantity { get; set; }
    }
}
