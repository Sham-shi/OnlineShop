using OnlineShop_DBFirst.Windows.Abstracts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace OnlineShop_DBFirst.Windows
{
    /// <summary>
    /// Логика взаимодействия для ChangeWarehouse.xaml
    /// </summary>
    public partial class ChangeWarehouse : BaseChangeWindow
    {
        public ChangeWarehouse() : base("warehouses")
        {
            InitializeComponent();
        }

        private void bt_Change_Click(object sender, RoutedEventArgs e)
        {
            SaveChanges();
        }

        private void bt_Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override DataGrid GetDataGrid() => dg_Warehouses;
    }
}
