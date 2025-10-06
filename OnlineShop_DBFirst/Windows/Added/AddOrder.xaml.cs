using OnlineShop_DBFirst.DataLayers;
using OnlineShop_DBFirst.Interfaces;
using OnlineShop_DBFirst.Models.Tables;
using OnlineShop_DBFirst.Windows;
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
    /// Логика взаимодействия для AddOrder.xaml
    /// </summary>
    public partial class AddOrder : Window, IRequiredFieldsFilled
    {
        public ProductModel Product {  get; set; } = new ProductModel();
        private Dictionary<string, int> _users = new Dictionary<string, int>();

        public AddOrder(ProductModel product)
        {
            InitializeComponent();

            Product = product;
            txk_Title.Text = product.Title;
            txk_Price.Text = product.Price.ToString();

            FillUsers();
            cb_Users.ItemsSource = _users.Keys;

            uc_Quantity.MaxValue = SetMaxQuantity();
        }

        private decimal SetMaxQuantity()
        {
            try
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    string totalQuantity = $"select total_quantity from Get_total_quantity_for_each_product where product = '{Product.Title}'";
                    SqlDataAdapter adapter = new SqlDataAdapter(totalQuantity, conn);
                    SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);

                    DataSet ds = new DataSet();

                    adapter.Fill(ds);
                    DataTable dt = ds.Tables[0];

                    decimal.TryParse(dt.Rows[0][0].ToString(), out decimal result);

                    return result;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Close();
                return 0;
            }
        }

        private void FillUsers()
        {
            try
            {
                var users = DL.User.AllUsersInfo().ToList<UserModel>();

                foreach (var user in users)
                {
                    var temp = $"{user.Last_name} {user.First_name} {user.Middle_name}";
                    _users[temp] = user.User_id;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public bool IsRequiredFieldsFilled()
        {
            if (uc_Quantity.Value == 0 || string.IsNullOrWhiteSpace(uc_DeliveryAddress.Text) || cb_Users.SelectedIndex == -1)
            {
                return false;
            }

            return true;
        }

        private void bt_SetAnOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var user = ((DataRowView)cb_Users.SelectedItem).Row[0].ToString();

                _users.TryGetValue(user, out int uID);

                var res = DL.Order.AddOrder(uID, Product.Product_id, (int)uc_Quantity.Value, uc_DeliveryAddress.Text);

                if (res != 0)
                {
                    MessageBox.Show("Заказ добавлен");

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

        private void uc_Quantity_LostFocus(object sender, RoutedEventArgs e)
        {
            if (IsRequiredFieldsFilled())
            {
                bt_SetAnOrder.IsEnabled = true;
            }
        }

        private void uc_DeliveryAddress_LostFocus(object sender, RoutedEventArgs e)
        {
            if (IsRequiredFieldsFilled())
            {
                bt_SetAnOrder.IsEnabled = true;
            }
        }

        private void cb_Users_LostFocus(object sender, RoutedEventArgs e)
        {
            if (IsRequiredFieldsFilled())
            {
                bt_SetAnOrder.IsEnabled = true;
            }
        }
    }
}
