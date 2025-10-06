using OnlineShop_DBFirst.DataLayers;
using OnlineShop_DBFirst.Interfaces;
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

namespace OnlineShop_DBFirst.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddProduct.xaml
    /// </summary>
    public partial class AddProduct : Window, IRequiredFieldsFilled
    {
        public AddProduct()
        {
            InitializeComponent();
        }

        public bool IsRequiredFieldsFilled()
        {
            if (string.IsNullOrWhiteSpace(uc_Title.Text) || uc_Price.Value == 0)
            {
                return false;
            }

            return true;
        }

        private void uc_Title_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(uc_Title.Text))
            {
                MessageBox.Show("Некорректное название");

                uc_Title.Text = null;
            }

            if (IsRequiredFieldsFilled())
            {
                bt_Add.IsEnabled = true;
            }
        }

        private void uc_Price_LostFocus(object sender, RoutedEventArgs e)
        {
            if (uc_Price.Value == 0)
            {
                MessageBox.Show("Цена не может быть равна 0");
            }

            if (IsRequiredFieldsFilled())
            {
                bt_Add.IsEnabled = true;
            }
        }

        private void uc_Descryption_LostFocus(object sender, RoutedEventArgs e)
        {
            if (IsRequiredFieldsFilled())
            {
                bt_Add.IsEnabled = true;
            }
        }

        private void bt_Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var res = DL.Product.AddProduct(uc_Title.Text, uc_Descryption.Text, uc_Price.Value);


                if (res != 0)
                {
                    MessageBox.Show("Продукт добавлен");

                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
            }
        }

        private void bt_Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
