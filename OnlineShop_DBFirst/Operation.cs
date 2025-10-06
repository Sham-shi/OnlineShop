using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace OnlineShop_DBFirst
{
    public static class Operation
    {
        public static List<string> MainOperations { get; private set; } = new List<string>()
        {
            "Все пользователи",
            "Топ 5 пользователей по количеству заказов",
            "Количество заказов у каждого пользователя",
            "Количество товаров на складах по категориям",
            "Все категории продуктов",
            "Все продукты",
            "Все склады"
        };

        public static List<string> AddTables { get; private set; } = new List<string>()
        {
            "Пользователи",
            "Продукты",
            "Склады",
        };

        public static List<string> ChangeTables { get; private set; } = new List<string>()
        {
            "Пользователи",
            "Продукты",
            "Склады",
        };
    }

    public enum MainOperationType
    {
        AllUsers,
        Top5Users,
        EachUserOrders,
        ProductQuantity,
        AllCategories,
        AllProducts,
        AllWarhouses
    }

    public enum AddTableType
    {
        Users,
        Products,
        Warehouses
    }

    public enum ChangeTableType
    {
        Users,
        Products,
        Warehouses
    }
}
