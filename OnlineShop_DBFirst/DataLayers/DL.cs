using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.Linq;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineShop_DBFirst.Models.StoredProcedurs;
using OnlineShop_DBFirst.Models.Views;
using OnlineShop_DBFirst.Models.Tables;
using System.Security.Cryptography;

namespace OnlineShop_DBFirst.DataLayers
{
    public class DL
    {
        public static class Category
        {
            public static int AddCategory(string title, string description)
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    string addCategory = "[dbo].[Add_category]";
                    SqlCommand cmd = new SqlCommand()
                    {
                        CommandText = addCategory,
                        Connection = conn,
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("Description", description);

                    int res = cmd.ExecuteNonQuery();

                    return res;
                }
            }

            public static DataTable AllCategory()
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    var res = new List<CategoryModel>();

                    string allCategory = "select * from categories";

                    SqlDataAdapter adapter = new SqlDataAdapter(allCategory, conn);
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "categories");
                    DataTable dt = ds.Tables["categories"];
                    //res = dt.ToList<CategoryModel>();

                    return dt;
                }
            }
        }

        public static class Product
        {
            public static DataTable AllProducts()
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    //var res = new List<ProductModel>();

                    string allProducts = "select * from products";

                    SqlDataAdapter adapter = new SqlDataAdapter(allProducts, conn);
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "products");
                    DataTable dt = ds.Tables["products"];

                    //res = dt.ToList<ProductModel>();

                    return dt;
                }
            }

            public static int AddProduct(string title, string description, decimal price)
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    string addProduct = "[dbo].[Add_product]";
                    SqlCommand cmd = new SqlCommand()
                    {
                        CommandText = addProduct,
                        Connection = conn,
                        CommandType = CommandType.StoredProcedure
                    };

                    SqlCommandBuilder.DeriveParameters(cmd);
                    cmd.Parameters[1].Value = title;
                    cmd.Parameters[2].Value = description;
                    cmd.Parameters[3].Value = price;

                    int res = cmd.ExecuteNonQuery();

                    return res;
                }
            }

            public static int AddProductCategory(int productID, int categoryID)
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    string addProductCategory = "[dbo].[Add_products_categories]";
                    SqlCommand cmd = new SqlCommand()
                    {
                        CommandText = addProductCategory,
                        Connection = conn,
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("@product_id", productID);
                    cmd.Parameters.AddWithValue("@category_id", categoryID);

                    int res = cmd.ExecuteNonQuery();

                    return res;
                }
            }

            public static DataTable FindProductByTitleAndPriceRange(string title, decimal initialPrice, decimal finalPrice)
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    //var products = new List<FindProductByTitleAndPriceRange>();
                    var res = ConvertHelper.ToDataTable(db.Find_product_by_title_and_price_range(title, initialPrice, finalPrice).ToList());

                    //foreach (var item in res)
                    //{
                    //    var tmp = new FindProductByTitleAndPriceRange()
                    //    {
                    //        Title = item.title,
                    //        Description = item.description,
                    //        Price = item.price,
                    //    };

                    //    products.Add(tmp);
                    //}

                    return res;
                }
            }

            public static DataTable GetProductsByCategory(int categoryID)
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    //var products = new List<string>();
                    var res = ConvertHelper.ToDataTable(db.Get_product_by_category(categoryID).ToList());

                    //string tmp;
                    //foreach (var item in res)
                    //{
                    //    tmp = item;

                    //    products.Add(tmp);
                    //}

                    return res;
                }
            }

            public static DataTable GetProductsPaginated(int pageNumber, int pageSize)
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    //var products = new List<GetProductsPaginated>();
                    var res = ConvertHelper.ToDataTable(db.Get_products_paginated(pageNumber, pageSize).ToList());

                    //foreach (var item in res)
                    //{
                    //    var tmp = new GetProductsPaginated()
                    //    {
                    //        Title = item.title,
                    //        Description = item.description,
                    //        Total_quantity = item.total_quantity
                    //    };
                    //    products.Add(tmp);
                    //}

                    return res;
                }
            }

            public static DataTable GetProductsTotalQuantityForTwoCategories(int firstCategoryID, int secondCategoryID)
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    //var products = new List<GetProductsTotalQuantityForTwoCategories>();
                    var res = ConvertHelper.ToDataTable(db.Get_products_total_quantity_for_two_categories(firstCategoryID, secondCategoryID).ToList());

                    //foreach (var item in res)
                    //{
                    //    var tmp = new GetProductsTotalQuantityForTwoCategories()
                    //    {
                    //        Category = item.category,
                    //        Total_quantity = item.total_quantity
                    //    };
                    //    products.Add(tmp);
                    //}

                    return res;
                }
            }

            public static DataTable GetProductsTotalQuantityForEachCategory()
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    //var products = new List<GetProductsTotalQuantityForEachCategory>();
                    var res = ConvertHelper.ToDataTable(db.Get_products_total_quantity_for_each_category.ToList());

                    //foreach (var item in res)
                    //{
                    //    var tmp = new GetProductsTotalQuantityForEachCategory()
                    //    {
                    //        Category = item.category,
                    //        Total_quantity = item.total_quantity
                    //    };
                    //    products.Add(tmp);
                    //}

                    return res;
                }
            }

            public static DataTable GetTotalQuantityForEachProduct()
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    //var products = new List<GetTotalQuantityForEachProduct>();
                    var res = ConvertHelper.ToDataTable(db.Get_total_quantity_for_each_product.ToList());

                    //foreach (var item in res)
                    //{
                    //    var tmp = new GetTotalQuantityForEachProduct()
                    //    {
                    //        Category = item.category,
                    //        Product = item.product,
                    //        Total_quantity = item.total_quantity
                    //    };
                    //    products.Add(tmp);
                    //}

                    return res;
                }
            }
        }

        public static class User
        {
            public static int AddUser(string login, string password, string firstName, string lastname, string middleName, string email, string phone)
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    string addUser = "[dbo].[Add_user]";
                    SqlCommand cmd = new SqlCommand()
                    {
                        CommandText = addUser,
                        Connection = conn,
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@first_name", firstName);
                    cmd.Parameters.AddWithValue("@last_name", lastname);
                    cmd.Parameters.AddWithValue("@middle_name", middleName);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@phone", phone);

                    int res = cmd.ExecuteNonQuery();

                    return res;
                }
            }

            public static DataTable AllUsersInfo()
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    //var users = new List<AllUsersInfo>();
                    var res = ConvertHelper.ToDataTable(db.All_users_info.ToList());

                    //foreach (var item in res)
                    //{
                    //    var tmp = new AllUsersInfo()
                    //    {
                    //        User_id = item.user_id,
                    //        Login = item.login,
                    //        First_name = item.first_name,
                    //        Last_name = item.last_name,
                    //        Middle_name = item.middle_name,
                    //        Email = item.email,
                    //        Phone = item.phone,
                    //        Registration_date = item.registration_date
                    //    };
                    //    users.Add(tmp);
                    //}

                    return res;
                }
            }

            public static DataTable Top5UsersByOrdersCount()
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (DataContext dataContext = new DataContext(constr))
                {
                    Table<Top5UsersByOrdersCount> users = dataContext.GetTable<Top5UsersByOrdersCount>();
                    
                    var res = ConvertHelper.ToDataTable(users.ToList());
                    return res;
                }
            }

            public static DataTable UsersByOrdersCount()
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    //var users = new List<UsersByOrdersCount>();
                    var res = ConvertHelper.ToDataTable(db.Users_by_orders_count.ToList());

                    //foreach (var item in res)
                    //{
                    //    var tmp = new UsersByOrdersCount()
                    //    {
                    //        Login = item.login,
                    //        First_name = item.first_name,
                    //        Last_name = item.last_name,
                    //        Email = item.email,
                    //        Phone = item.phone,
                    //        Registration_date = item.registration_date,
                    //        Orders_count = item.orders_count
                    //    };
                    //    users.Add(tmp);
                    //}

                    return res;
                }
            }
        }

        public static class Warehouse
        {
            public static DataTable AllWarehouses()
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    //var res = new List<WarehouseModel>();

                    string allProducts = "select * from warehouses";

                    SqlDataAdapter adapter = new SqlDataAdapter(allProducts, conn);
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "products");
                    DataTable dt = ds.Tables["products"];

                    //res = dt.ToList<WarehouseModel>();

                    return dt;
                }
            }

            public static int AddWarehouse(string title, string address)
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    string addWarehouse = "[dbo].[Add_warehouse]";
                    SqlCommand cmd = new SqlCommand()
                    {
                        CommandText = addWarehouse,
                        Connection = conn,
                        CommandType = CommandType.StoredProcedure
                    };


                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("address", address);

                    int res = cmd.ExecuteNonQuery();

                    return res;
                }
            }
        }

        public static class Order
        {
            public static int AddOrder(int userID, int productID, int quantity, string deliveryAddress)
            {
                string constr = ConfigurationManager.ConnectionStrings["OnlineShop_db"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();

                    string addOrder = "[dbo].[Add_order]";
                    SqlCommand cmd = new SqlCommand()
                    {
                        CommandText = addOrder,
                        Connection = conn,
                        CommandType = CommandType.StoredProcedure
                    };

                    cmd.Parameters.AddWithValue("@user_id", userID);
                    cmd.Parameters.AddWithValue("@product_id", productID);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@delivery_address", deliveryAddress);

                    int res = cmd.ExecuteNonQuery();

                    return res;
                }
            }

            public static DataTable OrdersByUserAndDateRange(int userID, DateTime initialDate, DateTime finalDate)
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    var res = ConvertHelper.ToDataTable(db.Orders_by_user_and_date_range(userID, initialDate, finalDate).ToList());

                    return res;
                }
            }
        }

        public static class Picture
        {
            public static byte[] GetPictureBytesByProductID(int productID)
            {
                using (var db = new OnlineShopEkz_DBEntities())
                {
                    var res = db.Get_pictureBytes_by_product_id(productID).ToList()[0];

                    return res;
                }
            }
        }
    }
}
