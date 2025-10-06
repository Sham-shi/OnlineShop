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
    /// Логика взаимодействия для AddWarehouse.xaml
    /// </summary>
    public partial class AddWarehouse : Window, IRequiredFieldsFilled
    {
        public AddWarehouse()
        {
            InitializeComponent();
        }

        private void uc_Title_LostFocus(object sender, RoutedEventArgs e)
        {
            if (IsRequiredFieldsFilled())
            {
                bt_Add.IsEnabled = true;
            }
        }

        private void uc_Address_LostFocus(object sender, RoutedEventArgs e)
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
                var res = DL.Warehouse.AddWarehouse(uc_Title.Text, uc_Address.Text);

                if (res != 0)
                {
                    MessageBox.Show("Склад добавлен");

                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void bt_Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        public bool IsRequiredFieldsFilled()
        {
            if (string.IsNullOrWhiteSpace(uc_Title.Text) || string.IsNullOrWhiteSpace(uc_Address.Text))
            {
                return false;
            }

            return true;
        }
    }
}
