using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Model.Models
{
    public class warehouse
    {
        [Key]
        public int warehouse_id { get; set; }

        [Required, StringLength(100)]
        public string title { get; set; }

        [Required, StringLength(500)]
        public string address { get; set; }

        public virtual ICollection<products_warehouses> products_warehouses { get; set; } = new List<products_warehouses>();
    }
}
