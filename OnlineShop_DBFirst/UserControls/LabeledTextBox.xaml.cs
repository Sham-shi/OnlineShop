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
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace OnlineShop_DBFirst.UserControls
{
    /// <summary>
    /// Логика взаимодействия для AddUser.xaml
    /// </summary>
    public partial class LabeledTextBox : UserControl
    {
        public string Title { get; set; }
        public int MaxLength { get; set; }
        public string ToolTipText { get; set; }

        public LabeledTextBox()
        {
            InitializeComponent();
            DataContext = this;
        }

        public static readonly DependencyProperty TBText =
            DependencyProperty.Register("Text", typeof(string), typeof(LabeledTextBox));

        public string Text
        {
            get
            {
                return (string)GetValue(TBText);
            }
            set
            {
                SetValue(TBText, value);
            }
        }

        public static readonly RoutedEvent TextChangedEvent = EventManager.RegisterRoutedEvent("TextChanged", RoutingStrategy.Bubble,
                                                                typeof(RoutedEventHandler), typeof(LabeledTextBox));

        public event RoutedEventHandler TextChanged
        {
            add { AddHandler(TextChangedEvent, value); }
            remove { RemoveHandler(TextChangedEvent, value); }
        }

        private void txtLimitedInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            Text = txtLimitedInput.Text;

            RaiseEvent(new RoutedEventArgs(TextChangedEvent));
        }
    }
}
