using LINQ_Task_on_Bikestores_DB.Data;
using Microsoft.EntityFrameworkCore;

namespace LINQ_Task_on_Bikestores_DB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _context = new ApplicationDbContext();

            //1-List all customers' first and last names along with their email addresses.
            var customers = _context.Customers.AsQueryable().Select(c => new
            {
             c.FirstName,
              c.LastName,
              c.Email
           });
            foreach (var customer in customers)
            {
                Console.WriteLine($"Name: {customer.FirstName} {customer.LastName}, Email: {customer.Email}");
            }
            //2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
            var orders = _context.Orders.AsQueryable().Where(o => o.StaffId == 3);
            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Staff ID: {order.StaffId}");
            }
            //Get all products that belong to a category named "Mountain Bikes".
            var products = _context.Products.Include(p => p.Category).Where(p => p.Category.CategoryName == "Mountain Bikes");
            foreach (var product in products)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Category: {product.Category.CategoryName}");
            }
            //4-Count the total number of orders per store.
            var orderCounts = _context.Orders.GroupBy(o => o.StoreId).Select(g => new
            {
                StoreId = g.Key,
                OrderCount = g.Count()
            });
            foreach (var count in orderCounts)
            {
                Console.WriteLine($"Store ID: {count.StoreId}, Order Count: {count.OrderCount}");
            }
            //5- List all orders that have not been shipped yet (shipped_date is null).
            var nulldOrders = _context.Orders.AsQueryable().Where(o => o.ShippedDate == null);
            foreach (var order in nulldOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Shipped Date: {order.ShippedDate}");
            }
            //6- Display each customer’s full name and the number of orders they have placed.
            var customerOrders = _context.Customers.Select(c => new
            {
                FullName = c.FirstName + " " + c.LastName,
                OrderCount = c.Orders.Count()
            });
            foreach (var customerOrder in customerOrders)
            {
                Console.WriteLine($"Customer: {customerOrder.FullName}, Order Count: {customerOrder.OrderCount}");
            }
            //7- List all products that have never been ordered (not found in order_items).
            var neverOrderedProducts = _context.Products.Where(p => p.OrderItems.Count == 0);
            foreach (var product in neverOrderedProducts)
            {
                Console.WriteLine($"Product Name: {product.ProductName}");
            }
            //8- Display products that have a quantity of less than 5 in any store stock.
            var lowProducts = _context.Products.Where(p => p.Stocks.Count(s => s.Quantity < 5) > 0);
            foreach (var product in lowProducts)
            {
                Console.WriteLine($"Product Name: {product.ProductName}");
            }
            //9- Retrieve the first product from the products table.
            var firstProduct = _context.Products.FirstOrDefault();
            if (firstProduct != null)
            {
                Console.WriteLine($"First Product: {firstProduct.ProductName}");
            }
            //10- Retrieve all products from the products table with a certain model year.
            var modelYearProducts = _context.Products.Where(p => p.ModelYear == 2022);
            foreach (var product in modelYearProducts)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Model Year: {product.ModelYear}");
            }
            //11- Display each product with the number of times it was ordered.
            var productOCounts = _context.Products.Select(p => new
            {
                p.ProductName,
                OrderCount = p.OrderItems.Count()
            });
            foreach (var productOCount in productOCounts)
            {
                Console.WriteLine($"Product: {productOCount.ProductName}, Order Count: {productOCount.OrderCount}");
            }
            //12- Count the number of products in a specific category.
            var categoryPCount = _context.Products.Count(p => p.CategoryId == 1);
            Console.WriteLine($"Number of Products: {categoryPCount}");
            //13- Calculate the average list price of products.
            var averageLPrice = _context.Products.Average(p => p.ListPrice);
            Console.WriteLine($"Average List Price: {averageLPrice}");
            //14- Retrieve a specific product from the products table by ID.
            var sProduct = _context.Products.FirstOrDefault(p => p.ProductId == 1);
            if (sProduct != null)
            {
                Console.WriteLine($"Product Name: {sProduct.ProductName}, Product ID: {sProduct.ProductId}");
            }
            //15- List all products that were ordered with a quantity greater than 3 in any order.
            var pOrdered = _context.Products.Where(p => p.OrderItems.Count(i => i.Quantity > 3) > 0);
            foreach (var product in pOrdered)
            {
                Console.WriteLine($"Product Name: {product.ProductName}");
            }
            //16- Display each staff member’s name and how many orders they processed.
            var staffOrders = _context.Staffs.Select(s => new
            {
                FullName = s.FirstName + " " + s.LastName,
                OrderCount = s.Orders.Count()
            });
            foreach (var staffOrder in staffOrders)
            {
                Console.WriteLine($"Staff Member: {staffOrder.FullName}, Order Count: {staffOrder.OrderCount}");
            }
            //17- List active staff members only (active = true) along with their phone numbers.
            var activeStaff = _context.Staffs.Where(s => s.Active != null).Select(s => new
            {
                FullName = s.FirstName + " " + s.LastName,
                s.Phone
            });
            foreach (var staff in activeStaff)
            {
                Console.WriteLine($"Staff Member: {staff.FullName}, Phone: {staff.Phone}");
            }
            //18- List all products with their brand name and category name.
            var allproducts = _context.Products.Include(p => p.Brand) .Include(p => p.Category);
            foreach (var product in allproducts)
            {
                Console.WriteLine($"Product Name: {product.ProductName}, Brand: {product.Brand.BrandName}, Category: {product.Category.CategoryName}");
            }
            //19- Retrieve orders that are completed.
            var completedOrders = _context.Orders.Where(o => o.OrderStatus ==4);
            foreach (var order in completedOrders)
            {
                Console.WriteLine($"Order ID: {order.OrderId}, Order Status: {order.OrderStatus}");
            }
            //20- List each product with the total quantity sold (sum of quantity from order_items).
            var totalQSold = _context.Products.Select(p => new
            {
                p.ProductName,
                TotalqSold = p.OrderItems.Sum(i => i.Quantity)
            });
            foreach(var product in totalQSold)
            {
                Console.WriteLine($"Product: {product.ProductName}, Total Quantity Sold: {product.TotalqSold}");
            }

        }
    }
}
