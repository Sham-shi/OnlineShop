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

namespace OnlineShop_DBFirst.Windows.Abstracts
{
    public abstract partial class BaseChangeWindow : Window
    {
        protected string ConnectionString { get; }
        protected DataSet DataSet { get; set; }
        protected string TableName { get; }

        protected BaseChangeWindow(string tableName)
        {
            TableName = tableName;
            ConnectionString = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
            //без события ругается на строку GetDataGrid().ItemsSource = DataSet.Tables[TableName].DefaultView;
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            FillTable();
        }

        protected virtual void FillTable()
        {
            try
            {
                DataSet = new DataSet();
                using (var conn = new SqlConnection(ConnectionString))
                using (var adapter = new SqlDataAdapter($"SELECT * FROM {TableName}", conn))
                {
                    var builder = new SqlCommandBuilder(adapter);
                    adapter.Fill(DataSet, TableName);
                    GetDataGrid().ItemsSource = DataSet.Tables[TableName].DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        protected virtual void SaveChanges()
        {
            if (DataSet == null || !DataSet.HasChanges())
            {
                MessageBox.Show("Нет изменений для сохранения.");
                return;
            }

            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                using (var adapter = new SqlDataAdapter($"SELECT * FROM {TableName}", conn))
                {
                    var builder = new SqlCommandBuilder(adapter);
                    var changes = DataSet.GetChanges();
                    if (changes != null)
                    {
                        adapter.Update(changes, TableName);
                        DataSet.Merge(changes);
                        DataSet.AcceptChanges();
                    }
                }

                MessageBox.Show("Изменения успешно сохранены.");
                FillTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                DataSet?.RejectChanges();
            }
        }

        protected abstract DataGrid GetDataGrid();
    }
}
