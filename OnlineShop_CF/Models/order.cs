using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OnlineShop_CF.Models;

namespace Model.Models
{
    public class order
    {
        [Key]
        public int order_id { get; set; }

        [Required]
        public int user_id { get; set; }

        public DateTime? order_date { get; set; }

        [Required]
        public decimal total_amount { get; set; }

        [Required]
        public int status_id { get; set; }

        [StringLength(500)]
        public string delivery_address { get; set; }

        public virtual order_statuses order_statuses { get; set; }
        public virtual ICollection<order_history> order_histories { get; set; }
        public virtual user user { get; set; }
        public virtual ICollection<order_items> order_items { get; set; }
    }
}
