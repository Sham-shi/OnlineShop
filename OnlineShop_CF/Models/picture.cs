using Model.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_CF.Models
{
    public class picture
    {
        [Key]
        public int picture_id { get; set; }

        [Required, StringLength(200)]
        public string title { get; set; }

        [Column(name: "picture")]
        public byte[] pictureBytes { get; set; }

        [Required]
        public int product_id { get; set; }

        public virtual product product { get; set; }
    }
}
