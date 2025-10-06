using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Model.Models
{
    [Table(name: "products_warehouses")]
    public class products_warehouses
    {
        [Key, Column(Order = 0), DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int product_id { get; set; }

        [Key, Column(Order = 1), DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int warehouse_id { get; set; }

        public int? quantity { get; set; }

        public virtual product product { get; set; }
        public virtual warehouse warehouse { get; set; }
    }
}
