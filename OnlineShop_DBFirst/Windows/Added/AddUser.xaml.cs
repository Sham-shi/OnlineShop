using OnlineShop_DBFirst.DataLayers;
using OnlineShop_DBFirst.Interfaces;
using OnlineShop_DBFirst.Windows;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Логика взаимодействия для AddUser.xaml
    /// </summary>
    public partial class AddUser : Window, IRequiredFieldsFilled
    {
        public AddUser()
        {
            InitializeComponent();
        }

        private void bt_Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var res = DL.User.AddUser(uc_Login.Text, uc_Password.Text,
                                            uc_FirstName.Text, uc_LastName.Text,
                                            uc_MiddleName.Text, uc_Email.Text, uc_Phone.Text);

                if (res != 0)
                {
                    MessageBox.Show("Пользователь добавлен");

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
            this.Close();
        }

        public bool IsRequiredFieldsFilled()
        {
            if (String.IsNullOrWhiteSpace(uc_Login.Text) ||
                String.IsNullOrWhiteSpace(uc_Password.Text) ||
                String.IsNullOrWhiteSpace(uc_FirstName.Text) ||
                String.IsNullOrWhiteSpace(uc_Email.Text) ||
                String.IsNullOrWhiteSpace(uc_Phone.Text))
            {
                return false;
            }

            return true;
        }

        private void uc_Login_LostFocus(object sender, RoutedEventArgs e)
        {
            if (uc_Login.Text != null)
            {
                Regex login_regex = new Regex("^[a-zA-Z][a-zA-Z0-9]{5,}$");

                if (login_regex.IsMatch(uc_Login.Text))
                {
                    if (IsRequiredFieldsFilled())
                    {
                        bt_Save.IsEnabled = true;
                    }
                }
                else
                {
                    MessageBox.Show("Некорректный логин");
                    uc_Login.Text = null;
                    return;
                }
            }
        }

        private void uc_Password_LostFocus(object sender, RoutedEventArgs e)
        {
            if (uc_Password.Text != null)
            {
                // * - \x2A; ! - \x21; . - \x2E
                Regex login_regex = new Regex(@"^[a-zA-Z][a-zA-Z0-9\x2A\x2E\x21]{8,}$");

                if (login_regex.IsMatch(uc_Password.Text))
                {
                    if (IsRequiredFieldsFilled())
                    {
                        bt_Save.IsEnabled = true;
                    }
                }
                else
                {
                    MessageBox.Show("Некорректный пароль");
                    uc_Password.Text = null;
                    return;
                }
            }
        }

        private void uc_FirstName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrWhiteSpace(uc_FirstName.Text))
            {
                if (IsRequiredFieldsFilled())
                {
                    bt_Save.IsEnabled = true;
                }
            }
        }

        private void uc_LastName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (IsRequiredFieldsFilled())
            {
                bt_Save.IsEnabled = true;
            }
        }

        private void uc_MiddleName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (IsRequiredFieldsFilled())
            {
                bt_Save.IsEnabled = true;
            }
        }

        private void uc_Email_LostFocus(object sender, RoutedEventArgs e)
        {
            if (isValidEmail(uc_Email.Text))
            {
                if (IsRequiredFieldsFilled())
                {
                    bt_Save.IsEnabled = true;
                }
            }
            else
            {
                MessageBox.Show("Некорректный email");
                uc_Email.Text = null;
                return;
            }
        }

        private bool isValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            try
            {
                var addr = new MailAddress(email);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void uc_Phone_LostFocus(object sender, RoutedEventArgs e)
        {
            if (uc_Phone.Text != null)
            {
                if (uc_Phone.Text.StartsWith("+7") && uc_Phone.Text.Length == 12 ||
                    uc_Phone.Text.StartsWith("8") && uc_Phone.Text.Length == 11)
                {
                    var tmpPhone = uc_Phone.Text.Substring(1);

                    if (tmpPhone.All(char.IsDigit))
                    {
                        if (IsRequiredFieldsFilled())
                        {
                            bt_Save.IsEnabled = true;
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Некорректный номер телефона");
                    uc_Phone.Text = null;
                    return;
                }
            }
        }
    }
}
