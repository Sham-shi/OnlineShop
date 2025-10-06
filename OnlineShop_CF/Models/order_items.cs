using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Model.Models
{
    public class order_items
    {
        [Key]
        public int order_item_id { get; set; }

        [Required]
        public int order_id { get; set; }

        [Required]
        public int product_id { get; set; }

        public int? quantity { get; set; }

        [Required]
        public decimal price { get; set; }

        public virtual order order { get; set; }
        public virtual product product { get; set; }
    }
}
