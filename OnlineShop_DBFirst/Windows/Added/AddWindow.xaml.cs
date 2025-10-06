using OnlineShop_DBFirst.Windows;
using System;
using System.Collections.Generic;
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

namespace OnlineShop_DBFirst
{
    /// <summary>
    /// Логика взаимодействия для AddWindow.xaml
    /// </summary>
    public partial class AddWindow : Window
    {
        
        public AddWindow()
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
                    if (lb_Tables.SelectedIndex == (int)AddTableType.Users)
                    {
                        AddUser addUser = new AddUser();
                        addUser.Owner = this;

                        addUser.ShowDialog();
                    }
                    else if (lb_Tables.SelectedIndex == (int)AddTableType.Products)
                    {
                        AddProduct addProduct = new AddProduct();
                        addProduct.Owner = this;

                        addProduct.ShowDialog();
                    }
                    else if (lb_Tables.SelectedIndex == (int)AddTableType.Warehouses)
                    {
                        AddWarehouse addWarehouse = new AddWarehouse();
                        addWarehouse.Owner = this;

                        addWarehouse.ShowDialog();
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
