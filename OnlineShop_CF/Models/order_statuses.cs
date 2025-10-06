using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Model.Models;

namespace OnlineShop_CF.Models
{
    public class order_statuses
    {
        [Key]
        public int status_id { get; set; }

        [Required]
        public string status_name { get; set; }

        public string description { get; set; }

        public virtual ICollection<order> orders { get; set; } = new List<order>();
    }
}
