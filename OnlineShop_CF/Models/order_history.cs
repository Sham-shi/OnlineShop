using OnlineShop_CF.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Model.Models
{
    public class order_history
    {
        [Key]
        public int history_id { get; set; }

        [Required]
        public int order_id { get; set; }

        [ForeignKey("order_statuses")]
        public int? previous_status_id { get; set; }

        [Required, ForeignKey("order_statuses1")]
        public int new_status_id { get; set; }

        public DateTime? change_date { get; set; }

        [StringLength(500)]
        public string comment { get; set; }

        public virtual order_statuses order_statuses { get; set; }
        public virtual order_statuses order_statuses1 { get; set; }
        public virtual order order { get; set; }
    }
}
