using OnlineShop_DBFirst.DataLayers;
using OnlineShop_DBFirst.Models.Tables;
using OnlineShop_DBFirst.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Linq;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OnlineShop_DBFirst
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DataTable dataTable = null;
        string str = "";

        public ProductModel Product { get; set; } = new ProductModel();

        private DataGridRow firstRow;

        public MainWindow()
        {
            InitializeComponent();

            cb_Operations.ItemsSource = Operation.MainOperations;

            dataTable = new DataTable();
            dg_ShowTables.ItemsSource = dataTable.DefaultView;
        }

        private void cb_Operations_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bt_Order.Visibility = Visibility.Hidden;

            try
            {
                ProductImage.Source = null;

                if (cb_Operations.SelectedItem != null)
                {
                    if (cb_Operations.SelectedIndex == (int)MainOperationType.AllUsers)
                    {
                        dataTable = DL.User.AllUsersInfo();

                        dg_ShowTables.ItemsSource = dataTable.DefaultView;
                    }
                    else if (cb_Operations.SelectedIndex == (int)MainOperationType.Top5Users)
                    {
                        dataTable = DL.User.Top5UsersByOrdersCount();

                        dg_ShowTables.ItemsSource = dataTable.DefaultView;
                    }
                    else if (cb_Operations.SelectedIndex == (int)MainOperationType.EachUserOrders)
                    {
                        dataTable = DL.User.UsersByOrdersCount();

                        dg_ShowTables.ItemsSource = dataTable.DefaultView;
                    }
                    else if (cb_Operations.SelectedIndex == (int)MainOperationType.ProductQuantity)
                    {
                        dataTable = DL.Product.GetProductsTotalQuantityForEachCategory();

                        dg_ShowTables.ItemsSource = dataTable.DefaultView;
                    }
                    else if (cb_Operations.SelectedIndex == (int)MainOperationType.AllCategories)
                    {
                        dataTable = DL.Category.AllCategory();

                        dg_ShowTables.ItemsSource = dataTable.DefaultView;
                    }
                    else if (cb_Operations.SelectedIndex == (int)MainOperationType.AllProducts)
                    {
                        dataTable = DL.Product.AllProducts();

                        dg_ShowTables.ItemsSource = dataTable.DefaultView;
                    }
                    else if (cb_Operations.SelectedIndex == (int)MainOperationType.AllWarhouses)
                    {
                        dataTable = DL.Warehouse.AllWarehouses();

                        dg_ShowTables.ItemsSource = dataTable.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void bt_Clear_Click(object sender, RoutedEventArgs e)
        {
            dg_ShowTables.ItemsSource = null;
            cb_Operations.SelectedIndex = -1;
            dataTable = null;
            ProductImage.Source = null;
        }

        private void dg_ShowTables_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dg_ShowTables.SelectedItem != null)
                {
                    if (cb_Operations.SelectedIndex == (int)MainOperationType.AllProducts)
                    {
                        DataRowView selectedProduct = (DataRowView)dg_ShowTables.SelectedItem;

                        var index = (int)selectedProduct.Row[0];

                        var bytes = DL.Picture.GetPictureBytesByProductID(index);

                        ProductImage.Source = PictureHelper.ConvertByteToImage(bytes);

                        bt_Order.Visibility = Visibility.Visible;

                        Product.Product_id = (int)selectedProduct.Row[0];
                        Product.Title = (string)selectedProduct.Row[1];
                        Product.Description = (string)selectedProduct.Row[2];
                        Product.Price = (decimal)selectedProduct.Row[3];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void bt_Add_Click(object sender, RoutedEventArgs e)
        {
            AddWindow addWindow = new AddWindow();
            addWindow.Owner = this;

            addWindow.ShowDialog();
        }

        private void bt_Order_Click(object sender, RoutedEventArgs e)
        {
            AddOrder addOrder = new AddOrder(Product);
            addOrder.Owner = this;

            addOrder.ShowDialog();
        }

        private void bt_Change_Click(object sender, RoutedEventArgs e)
        {
            ChangeWindow changeWindow = new ChangeWindow();
            changeWindow.Owner = this;

            changeWindow.ShowDialog();
        }
    }
}
