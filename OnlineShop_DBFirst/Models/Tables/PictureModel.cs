using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop_DBFirst.Models.Tables
{
    public class PictureModel
    {
        public int picture_id { get; set; }
        public string title { get; set; }
        public byte[] picture { get; set; }
        public int product_id { get; set; }
    }
}
