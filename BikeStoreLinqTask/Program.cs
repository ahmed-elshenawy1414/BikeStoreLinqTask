using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BikeStoreLinqTask.Models;

class Program
{
    static void Main(string[] args)
    {
        using var context = new BikeStoresContext();

        Console.WriteLine("\n==1==");

        Task1(context);

        Console.WriteLine("\n==2==");

        Task2(context);

        Console.WriteLine("\n==3==");

        Task3(context);

        Console.WriteLine("\n==4==");

        Task4(context);

        Console.WriteLine("\n==5==");

        Task5(context);

        Console.WriteLine("\n==6==");

        Task6(context);

        Console.WriteLine("\n==7==");

        Task7(context);

        Console.WriteLine("\n==8==");

        Task8(context);

        Console.WriteLine("\n==9==");

        Task9(context);

        Console.WriteLine("\n==10==");

        Task10(context);
        Console.WriteLine("\n==11==");

        Task11(context);

        Console.WriteLine("\n==12==");

        Task12(context);

        Console.WriteLine("\n==13==");

        Task13(context);
        Console.WriteLine("\n==14==");

        Task14(context);

        Console.WriteLine("\n==15==");

        Task15(context);

        Console.WriteLine("\n==16==");

        Task16(context);

        Console.WriteLine("\n==17==");

        Task17(context);

        Console.WriteLine("\n==18==");

        Task18(context);

        Console.WriteLine("\n==19==");
        Task19(context);

        Console.WriteLine("\n==20==");
        Task20(context);
    }

    // 1- List all customers' first and last names along with their email addresses.
    static void Task1(BikeStoresContext context)
    {
        var result = context.Customers
            .Select(c => new
            {
                c.FirstName,
                c.LastName,
                c.Email
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.FirstName} {item.LastName} - {item.Email}");
        }
    }

    // 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
    static void Task2(BikeStoresContext context)
    {
        int staffId = 3;

        var result = context.Orders
            .Where(o => o.StaffId == staffId)
            .Select(o => new
            {
                o.OrderId,
                o.CustomerId,
                o.OrderDate,
                o.OrderStatus,
                o.StoreId,
                o.StaffId
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"OrderId: {item.OrderId}, CustomerId: {item.CustomerId}, Date: {item.OrderDate:d}, Status: {item.OrderStatus}");
        }
    }

    // 3- Get all products that belong to a category named "Mountain Bikes".
    static void Task3(BikeStoresContext context)
    {
        var result = context.Products
            .Where(p => p.Category.CategoryName == "Mountain Bikes")
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.ModelYear,
                p.ListPrice,
                CategoryName = p.Category.CategoryName
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.ProductId} - {item.ProductName} - {item.ModelYear} - {item.ListPrice} - {item.CategoryName}");
        }
    }

    // 4- Count the total number of orders per store.
    static void Task4(BikeStoresContext context)
    {
        var result = context.Orders
            .GroupBy(o => o.Store)
            .Select(g => new
            {
                g.Key.StoreId,
                g.Key.StoreName,
                OrdersCount = g.Count()
            })
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"StoreId: {item.StoreId}, StoreName: {item.StoreName}, OrdersCount: {item.OrdersCount}");
        }
    }

    // 5- List all orders that have not been shipped yet (shipped_date is null).
    static void Task5(BikeStoresContext context)
    {
        var result = context.Orders
            .Where(o => o.ShippedDate == null)
            .Select(o => new
            {
                o.OrderId,
                o.CustomerId,
                o.OrderDate,
                o.RequiredDate,
                o.ShippedDate
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"OrderId: {item.OrderId}, CustomerId: {item.CustomerId}, OrderDate: {item.OrderDate:d}, ShippedDate: null");
        }
    }

    // 6- Display each customer’s full name and the number of orders they have placed.
    static void Task6(BikeStoresContext context)
    {
        var result = context.Customers
            .Select(c => new
            {
                FullName = c.FirstName + " " + c.LastName,
                OrdersCount = c.Orders.Count()
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.FullName} - Orders: {item.OrdersCount}");
        }
    }

    // 7- List all products that have never been ordered (not found in order_items).
    static void Task7(BikeStoresContext context)
    {
        var result = context.Products
            .Where(p => !p.OrderItems.Any())
            .Select(p => new
            {
                p.ProductId,
                p.ProductName
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.ProductId} - {item.ProductName}");
        }
    }

    // 8- Display products that have a quantity of less than 5 in any store stock.
    static void Task8(BikeStoresContext context)
    {
        var result = context.Stocks
            .Where(s => s.Quantity < 5)
            .Select(s => new
            {
                s.ProductId,
                ProductName = s.Product.ProductName,
                s.StoreId,
                StoreName = s.Store.StoreName,
                s.Quantity
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"ProductId: {item.ProductId}, ProductName: {item.ProductName}, Store: {item.StoreName}, Quantity: {item.Quantity}");
        }
    }

    // 9- Retrieve the first product from the products table.
    static void Task9(BikeStoresContext context)
    {
        var result = context.Products
            .OrderBy(p => p.ProductId)
            .FirstOrDefault();

        if (result != null)
        {
            Console.WriteLine($"{result.ProductId} - {result.ProductName} - {result.ModelYear} - {result.ListPrice}");
        }
    }

    // 10- Retrieve all products from the products table with a certain model year.
    static void Task10(BikeStoresContext context)
    {
        int year = 2018;

        var result = context.Products
            .Where(p => p.ModelYear == year)
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                p.ModelYear,
                p.ListPrice
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.ProductId} - {item.ProductName} - {item.ModelYear} - {item.ListPrice}");
        }
    }

    // 11- Display each product with the number of times it was ordered.
    static void Task11(BikeStoresContext context)
    {
        var result = context.Products
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                TimesOrdered = p.OrderItems.Count()
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.ProductId} - {item.ProductName} - Times Ordered: {item.TimesOrdered}");
        }
    }

    // 12- Count the number of products in a specific category.
    static void Task12(BikeStoresContext context)
    {
        string categoryName = "Mountain Bikes";

        var result = context.Products
            .Count(p => p.Category.CategoryName == categoryName);

        Console.WriteLine($"Category: {categoryName}, Products Count: {result}");
    }

    // 13- Calculate the average list price of products.
    static void Task13(BikeStoresContext context)
    {
        var result = context.Products
            .Average(p => p.ListPrice);

        Console.WriteLine($"Average List Price = {result}");
    }

    // 14- Retrieve a specific product from the products table by ID.
    static void Task14(BikeStoresContext context)
    {
        int productId = 10;

        var result = context.Products
            .FirstOrDefault(p => p.ProductId == productId);

        if (result != null)
        {
            Console.WriteLine($"{result.ProductId} - {result.ProductName} - {result.ModelYear} - {result.ListPrice}");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
        
    }

    // 15- List all products that were ordered with a quantity greater than 3 in any order.
    static void Task15(BikeStoresContext context)
    {
        var result = context.OrderItems
            .Where(oi => oi.Quantity > 3)
            .Select(oi => new
            {
                oi.ProductId,
                ProductName = oi.Product.ProductName,
                oi.OrderId,
                oi.Quantity
            })
            .Distinct()
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"ProductId: {item.ProductId}, ProductName: {item.ProductName}, OrderId: {item.OrderId}, Quantity: {item.Quantity}");
        }
    }

    // 16- Display each staff member’s name and how many orders they processed.
    static void Task16(BikeStoresContext context)
    {
        var result = context.Staffs
            .Select(s => new
            {
                FullName = s.FirstName + " " + s.LastName,
                OrdersCount = s.Orders.Count()
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.FullName} - Orders Processed: {item.OrdersCount}");
        }
    }

    // 17- List active staff members only (active = true) along with their phone numbers.
    static void Task17(BikeStoresContext context)
    {
        var result = context.Staffs
            .Where(s => s.Active == 1)
            .Select(s => new
            {
                FullName = s.FirstName + " " + s.LastName,
                s.Phone
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.FullName} - Phone: {item.Phone}");
        }
    }

    // 18- List all products with their brand name and category name.
    static void Task18(BikeStoresContext context)
    {
        var result = context.Products
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                BrandName = p.Brand.BrandName,
                CategoryName = p.Category.CategoryName
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.ProductId} - {item.ProductName} - Brand: {item.BrandName} - Category: {item.CategoryName}");
        }
    }

    // 19- Retrieve orders that are completed.
    static void Task19(BikeStoresContext context)
    {
        var result = context.Orders
            .Where(o => o.OrderStatus == 4)
            .Select(o => new
            {
                o.OrderId,
                o.CustomerId,
                o.OrderDate,
                o.OrderStatus
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"OrderId: {item.OrderId}, CustomerId: {item.CustomerId}, OrderDate: {item.OrderDate:d}, Status: {item.OrderStatus}");
        }
    }

    // 20- List each product with the total quantity sold (sum of quantity from order_items).
    static void Task20(BikeStoresContext context)
    {
        var result = context.Products
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                TotalQuantitySold = p.OrderItems.Sum(oi => (int?)oi.Quantity) ?? 0
            })
            .Take(10)
            .ToList();

        foreach (var item in result)
        {
            Console.WriteLine($"{item.ProductId} - {item.ProductName} - Total Quantity Sold: {item.TotalQuantitySold}");
        }
    }
}