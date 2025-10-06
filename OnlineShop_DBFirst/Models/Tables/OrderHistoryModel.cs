using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OnlineShop_DBFirst.Models.Tables
{
    public class OrderHistoryModel
    {
        public int History_id { get; set; }
        public int Order_id { get; set; }
        public int? Previous_status_id { get; set; }
        public int New_status_id { get; set; }
        public DateTime? Change_date { get; set; }
        public string Comment { get; set; }
    }
}
