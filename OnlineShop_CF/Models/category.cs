using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models
{
    public class category
    {
        [Key]
        public int category_id { get; set; }

        [Required]
        [StringLength(100)]
        public string title { get; set; }

        [StringLength(100)]
        public string description { get; set; }

        public virtual ICollection<products_categories> products_categories { get; set; } = new List<products_categories>();
    }
}
