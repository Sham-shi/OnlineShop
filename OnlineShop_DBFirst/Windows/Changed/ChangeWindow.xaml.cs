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
    /// Логика взаимодействия для ChangeWindow.xaml
    /// </summary>
    public partial class ChangeWindow : Window
    {
        public ChangeWindow()
        {
            InitializeComponent();

            lb_Tables.ItemsSource = Operation.AddTables;
        }

        private void lb_Tables_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (lb_Tables.SelectedItem != null)
                {
                    if (lb_Tables.SelectedIndex == (int)ChangeTableType.Users)
                    {
                        ChangeUser changeUser = new ChangeUser();
                        changeUser.Owner = this;

                        changeUser.ShowDialog();
                    }
                    else if (lb_Tables.SelectedIndex == (int)ChangeTableType.Products)
                    {
                        ChangeProduct changeProduct = new ChangeProduct();
                        changeProduct.Owner = this;

                        changeProduct.ShowDialog();
                    }
                    else if (lb_Tables.SelectedIndex == (int)ChangeTableType.Warehouses)
                    {
                        ChangeWarehouse changeWarehouse = new ChangeWarehouse();
                        changeWarehouse.Owner = this;

                        changeWarehouse.ShowDialog();
                    }
                }

                lb_Tables.SelectedItem = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
