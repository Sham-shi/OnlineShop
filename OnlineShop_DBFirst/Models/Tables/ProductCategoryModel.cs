using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop_DBFirst.Models.Tables
{
    public class ProductCategoryModel
    {
        public int Product_id { get; set; }
        public int Category_id { get; set; }
    }
}
