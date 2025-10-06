using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using Model.Models;

namespace OnlineShop_CF.Models
{
    internal class OnlineShopDBContext : DbContext
    {
        public OnlineShopDBContext() : base("name = OnlineShopEkz_db") { }

        public virtual DbSet<category> Categories { get; set; }
        public virtual DbSet<order> Orders { get; set; }
        public virtual DbSet<order_history> Order_Histories { get; set; }
        public virtual DbSet<order_items> Order_Items { get; set; }
        public virtual DbSet<order_statuses> Order_Statuses { get; set; }
        public virtual DbSet<picture> Pictures { get; set; }
        public virtual DbSet<product> Products { get; set; }
        public virtual DbSet<products_categories> Products_Categories { get; set; }
        public virtual DbSet<products_warehouses> Products_Warehouses { get; set; }
        public virtual DbSet<user> Users { get; set; }
        public virtual DbSet<warehouse> Warehouses { get; set; }
    }
}
