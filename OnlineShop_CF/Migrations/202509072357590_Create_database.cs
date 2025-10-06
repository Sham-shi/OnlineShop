namespace OnlineShop_CF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Create_database : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.categories",
                c => new
                    {
                        category_id = c.Int(nullable: false, identity: true),
                        title = c.String(nullable: false, maxLength: 100),
                        description = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.category_id);
            
            CreateTable(
                "dbo.products_categories",
                c => new
                    {
                        product_id = c.Int(nullable: false),
                        category_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.product_id, t.category_id })
                .ForeignKey("dbo.categories", t => t.category_id, cascadeDelete: true)
                .ForeignKey("dbo.products", t => t.product_id, cascadeDelete: true)
                .Index(t => t.product_id)
                .Index(t => t.category_id);
            
            CreateTable(
                "dbo.products",
                c => new
                    {
                        product_id = c.Int(nullable: false, identity: true),
                        title = c.String(nullable: false, maxLength: 200),
                        description = c.String(maxLength: 1000),
                        price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        added_date = c.DateTime(),
                    })
                .PrimaryKey(t => t.product_id);
            
            CreateTable(
                "dbo.order_items",
                c => new
                    {
                        order_item_id = c.Int(nullable: false, identity: true),
                        order_id = c.Int(nullable: false),
                        product_id = c.Int(nullable: false),
                        quantity = c.Int(),
                        price = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.order_item_id)
                .ForeignKey("dbo.orders", t => t.order_id, cascadeDelete: true)
                .ForeignKey("dbo.products", t => t.product_id, cascadeDelete: true)
                .Index(t => t.order_id)
                .Index(t => t.product_id);
            
            CreateTable(
                "dbo.orders",
                c => new
                    {
                        order_id = c.Int(nullable: false, identity: true),
                        user_id = c.Int(nullable: false),
                        order_date = c.DateTime(),
                        total_amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        status_id = c.Int(nullable: false),
                        delivery_address = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.order_id)
                .ForeignKey("dbo.order_statuses", t => t.status_id, cascadeDelete: true)
                .ForeignKey("dbo.users", t => t.user_id, cascadeDelete: true)
                .Index(t => t.user_id)
                .Index(t => t.status_id);
            
            CreateTable(
                "dbo.order_history",
                c => new
                    {
                        history_id = c.Int(nullable: false, identity: true),
                        order_id = c.Int(nullable: false),
                        previous_status_id = c.Int(),
                        new_status_id = c.Int(nullable: false),
                        change_date = c.DateTime(),
                        comment = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.history_id)
                .ForeignKey("dbo.orders", t => t.order_id, cascadeDelete: true)
                .ForeignKey("dbo.order_statuses", t => t.previous_status_id)
                .ForeignKey("dbo.order_statuses", t => t.new_status_id, cascadeDelete: false)
                .Index(t => t.order_id)
                .Index(t => t.previous_status_id)
                .Index(t => t.new_status_id);
            
            CreateTable(
                "dbo.order_statuses",
                c => new
                    {
                        status_id = c.Int(nullable: false, identity: true),
                        status_name = c.String(nullable: false),
                        description = c.String(),
                    })
                .PrimaryKey(t => t.status_id);
            
            CreateTable(
                "dbo.users",
                c => new
                    {
                        user_id = c.Int(nullable: false, identity: true),
                        login = c.String(nullable: false, maxLength: 50),
                        password = c.String(nullable: false, maxLength: 100),
                        first_name = c.String(nullable: false, maxLength: 100),
                        last_name = c.String(maxLength: 100),
                        middle_name = c.String(maxLength: 100),
                        email = c.String(maxLength: 255),
                        phone = c.String(maxLength: 20),
                        registration_date = c.DateTime(),
                    })
                .PrimaryKey(t => t.user_id)
                .Index(t => t.login, unique: true)
                .Index(t => t.email, unique: true)
                .Index(t => t.phone, unique: true);
            
            CreateTable(
                "dbo.pictures",
                c => new
                    {
                        picture_id = c.Int(nullable: false, identity: true),
                        title = c.String(nullable: false, maxLength: 200),
                        picture = c.Binary(),
                        product_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.picture_id)
                .ForeignKey("dbo.products", t => t.product_id, cascadeDelete: true)
                .Index(t => t.product_id);
            
            CreateTable(
                "dbo.products_warehouses",
                c => new
                    {
                        product_id = c.Int(nullable: false),
                        warehouse_id = c.Int(nullable: false),
                        quantity = c.Int(),
                    })
                .PrimaryKey(t => new { t.product_id, t.warehouse_id })
                .ForeignKey("dbo.products", t => t.product_id, cascadeDelete: true)
                .ForeignKey("dbo.warehouses", t => t.warehouse_id, cascadeDelete: true)
                .Index(t => t.product_id)
                .Index(t => t.warehouse_id);
            
            CreateTable(
                "dbo.warehouses",
                c => new
                    {
                        warehouse_id = c.Int(nullable: false, identity: true),
                        title = c.String(nullable: false, maxLength: 100),
                        address = c.String(nullable: false, maxLength: 500),
                    })
                .PrimaryKey(t => t.warehouse_id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.products_warehouses", "warehouse_id", "dbo.warehouses");
            DropForeignKey("dbo.products_warehouses", "product_id", "dbo.products");
            DropForeignKey("dbo.products_categories", "product_id", "dbo.products");
            DropForeignKey("dbo.pictures", "product_id", "dbo.products");
            DropForeignKey("dbo.order_items", "product_id", "dbo.products");
            DropForeignKey("dbo.orders", "user_id", "dbo.users");
            DropForeignKey("dbo.order_items", "order_id", "dbo.orders");
            DropForeignKey("dbo.order_history", "new_status_id", "dbo.order_statuses");
            DropForeignKey("dbo.order_history", "previous_status_id", "dbo.order_statuses");
            DropForeignKey("dbo.orders", "status_id", "dbo.order_statuses");
            DropForeignKey("dbo.order_history", "order_id", "dbo.orders");
            DropForeignKey("dbo.products_categories", "category_id", "dbo.categories");
            DropIndex("dbo.products_warehouses", new[] { "warehouse_id" });
            DropIndex("dbo.products_warehouses", new[] { "product_id" });
            DropIndex("dbo.pictures", new[] { "product_id" });
            DropIndex("dbo.users", new[] { "phone" });
            DropIndex("dbo.users", new[] { "email" });
            DropIndex("dbo.users", new[] { "login" });
            DropIndex("dbo.order_history", new[] { "new_status_id" });
            DropIndex("dbo.order_history", new[] { "previous_status_id" });
            DropIndex("dbo.order_history", new[] { "order_id" });
            DropIndex("dbo.orders", new[] { "status_id" });
            DropIndex("dbo.orders", new[] { "user_id" });
            DropIndex("dbo.order_items", new[] { "product_id" });
            DropIndex("dbo.order_items", new[] { "order_id" });
            DropIndex("dbo.products_categories", new[] { "category_id" });
            DropIndex("dbo.products_categories", new[] { "product_id" });
            DropTable("dbo.warehouses");
            DropTable("dbo.products_warehouses");
            DropTable("dbo.pictures");
            DropTable("dbo.users");
            DropTable("dbo.order_statuses");
            DropTable("dbo.order_history");
            DropTable("dbo.orders");
            DropTable("dbo.order_items");
            DropTable("dbo.products");
            DropTable("dbo.products_categories");
            DropTable("dbo.categories");
        }
    }
}
