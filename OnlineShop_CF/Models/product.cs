using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Management.Instrumentation;
using OnlineShop_CF.Models;

namespace Model.Models
{
    public class product
    {
        [Key]
        public int product_id { get; set; }

        [Required, StringLength(200)]
        public string title { get; set; }

        [StringLength(1000)]
        public string description { get; set; }

        [Required]
        public decimal price { get; set; }

        public DateTime? added_date { get; set; }

        public virtual ICollection<products_warehouses> products_warehouses { get; set; } = new List<products_warehouses>();
        public virtual ICollection<products_categories> products_categories { get; set; } = new List<products_categories>();
        public virtual ICollection<order_items> order_items { get; set; } = new List<order_items>();
        public virtual ICollection<picture> pictures { get; set; } = new List<picture>();
    }
}
