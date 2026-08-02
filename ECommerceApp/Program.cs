using ECommerceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp
{
    public class Program
    {
        // Shared DbContext
        // Created once and used by all functions
        static AppDbContext context = new AppDbContext();

        // Shared login state
        // 0 means no user is logged in
        static int loggedInUserId = 0;

        static void Main(string[] args)
        {
            bool exitApp = false;

            while (!exitApp)
            {
                Console.WriteLine("\n===== E-Commerce Console App =====");
                Console.WriteLine(" 1. Register New User");
                Console.WriteLine(" 2. Login");
                Console.WriteLine(" 3. Add New Category");
                Console.WriteLine(" 4. Add New Product");
                Console.WriteLine(" 5. View All Products");
                Console.WriteLine(" 6. Place an Order");
                Console.WriteLine(" 7. View My Orders");
                Console.WriteLine(" 8. View Order Details");
                Console.WriteLine(" 9. Add a Review for an Order");
                Console.WriteLine("10. View All Reviews for a Product");
                Console.WriteLine("11. Logout");
                Console.WriteLine(" 0. Exit");

                Console.Write("Enter your choice: ");

                int choice;

                try
                {
                    choice = int.Parse(Console.ReadLine());
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        RegisterUser();
                        break;

                    case 2:
                        Login();
                        break;

                    case 3:
                        AddCategory();
                        break;

                    case 4:
                        AddProduct();
                        break;

                    case 5:
                        ViewAllProducts();
                        break;

                    case 6:
                        PlaceOrder();
                        break;

                    case 7:
                        ViewMyOrders();
                        break;

                    case 8:
                        ViewOrderDetails();
                        break;

                    case 9:
                        AddReview();
                        break;

                    case 10:
                        ViewReviewsForProduct();
                        break;

                    case 11:
                        Logout();
                        break;

                    case 0:
                        exitApp = true;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        // ===================== FUNCTIONS =====================

        static void RegisterUser()
        {
            Console.WriteLine("\n===== Register New User =====");

            Console.Write("Enter username: ");
            string userName = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(userName))
            {
                Console.WriteLine("Username cannot be empty.");
                return;
            }


            Console.Write("Enter email: ");
            string email = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Email cannot be empty.");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                Console.WriteLine("Please enter a valid email address.");
                return;
            }


            bool emailExists = context.Users
                .Any(u => u.Email.ToLower() == email.ToLower());

            if (emailExists)
            {
                Console.WriteLine("This email is already registered.");
                return;
            }


            Console.Write("Enter password: ");
            string password = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Password cannot be empty.");
                return;
            }


            User newUser = new User
            {
                UserName = userName,
                Email = email,
                Password = password
            };


            try
            {
                context.Users.Add(newUser);
                context.SaveChanges();

                Console.WriteLine(
                    $"User registered successfully. Your User ID is {newUser.UserId}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "An error occurred while registering the user.");

                Console.WriteLine(ex.Message);
            }
        }

        static void Login()
        {
            Console.WriteLine("\n===== Login =====");

            if (loggedInUserId != 0)
            {
                Console.WriteLine("A user is already logged in.");
                return;
            }

            Console.Write("Enter email: ");
            string email = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("Email cannot be empty.");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                Console.WriteLine("Please enter a valid email address.");
                return;
            }

            Console.Write("Enter password: ");
            string password = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Password cannot be empty.");
                return;
            }

            User user = context.Users
                .FirstOrDefault(u => u.Email.ToLower() == email.ToLower());

            if (user == null)
            {
                Console.WriteLine("No user was found with this email.");
                return;
            }

            if (user.Password != password)
            {
                Console.WriteLine("Incorrect password.");
                return;
            }

            loggedInUserId = user.UserId;

            Console.WriteLine($"Login successful. Welcome, {user.UserName}!");
        }

        static void AddCategory()
        {
            Console.WriteLine("\n===== Add New Category =====");

            Console.Write("Enter category name: ");
            string categoryName = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                Console.WriteLine("Category name cannot be empty.");
                return;
            }

            bool categoryExists = context.Categories
                .Any(c => c.CategoryName.ToLower() == categoryName.ToLower());

            if (categoryExists)
            {
                Console.WriteLine("This category already exists.");
                return;
            }

            Category newCategory = new Category
            {
                CategoryName = categoryName
            };

            try
            {
                context.Categories.Add(newCategory);
                context.SaveChanges();

                Console.WriteLine(
                    $"Category added successfully. Category ID: {newCategory.CategoryId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the category.");
            }
        }

        static void AddProduct()
        {
            Console.WriteLine("\n===== Add New Product =====");

            Console.Write("Enter product name: ");
            string productName = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(productName))
            {
                Console.WriteLine("Product name cannot be empty.");
                return;
            }

            Console.Write("Enter product price: ");
            string priceInput = Console.ReadLine()?.Trim();

            if (!decimal.TryParse(priceInput, out decimal price))
            {
                Console.WriteLine("Please enter a valid price.");
                return;
            }

            if (price <= 0)
            {
                Console.WriteLine("Product price must be greater than zero.");
                return;
            }

            Console.Write("Enter category ID: ");
            string categoryIdInput = Console.ReadLine()?.Trim();

            if (!int.TryParse(categoryIdInput, out int categoryId))
            {
                Console.WriteLine("Please enter a valid category ID.");
                return;
            }

            if (categoryId <= 0)
            {
                Console.WriteLine("Category ID must be greater than zero.");
                return;
            }

            Category category = context.Categories
                    .FirstOrDefault(c => c.CategoryId == categoryId);

            if (category == null)
            {
                Console.WriteLine("The entered category does not exist.");
                return;
            }

            bool productExists = context.Products
                .Any(p => p.ProductName.ToLower() == productName.ToLower()
                && p.CategoryId == categoryId);

            if (productExists)
            {
                Console.WriteLine(
                    "This product already exists in the selected category.");
                return;
            }


            Product newProduct = new Product
            {
                ProductName = productName,
                Price = price,
                CategoryId = categoryId
            };


            try
            {
                context.Products.Add(newProduct);
                context.SaveChanges();

                Console.WriteLine(
                    $"Product added successfully. Product ID: {newProduct.ProductId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the product.");
            }
        }

        static void ViewAllProducts()
        {
            Console.WriteLine("\n===== All Products =====");

            try
            {
                var products = context.Products
                    .Include(p => p.Category)
                    .ToList();

                if (products.Count == 0)
                {
                    Console.WriteLine("No products are available.");
                    return;
                }

                foreach (var product in products)
                {
                    Console.WriteLine(
                        $"Product ID: {product.ProductId}");
                    Console.WriteLine(
                        $"Product Name: {product.ProductName}");
                    Console.WriteLine(
                        $"Price: {product.Price}");
                    Console.WriteLine(
                        $"Category: {product.Category.CategoryName}");
                    Console.WriteLine("------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "An error occurred while retrieving the products.");
            }
        }

        static void PlaceOrder()
        {
            Console.WriteLine("\n===== Place an Order =====");

            if (loggedInUserId == 0)
            {
                Console.WriteLine("You must log in before placing an order.");
                return;
            }

            bool productsExist = context.Products.Any();

            if (!productsExist)
            {
                Console.WriteLine("No products are available to order.");
                return;
            }

            Order newOrder = new Order
            {
                OrderDate = DateTime.Now,
                UserId = loggedInUserId
            };

            context.Orders.Add(newOrder);

            bool productAdded = false;

            while (true)
            {
                Console.Write("Enter product ID (or 0 to finish): ");
                string productIdInput = Console.ReadLine()?.Trim();

                if (!int.TryParse(productIdInput, out int productId))
                {
                    Console.WriteLine("Please enter a valid product ID.");
                    continue;
                }

                if (productId == 0)
                {
                    break;
                }

                if (productId < 0)
                {
                    Console.WriteLine("Product ID must be greater than zero.");
                    continue;
                }

                Product product = context.Products
                    .FirstOrDefault(p => p.ProductId == productId);

                if (product == null)
                {
                    Console.WriteLine("The entered product does not exist.");
                    continue;
                }

                bool productAlreadyAdded = newOrder.OrderProducts
                    .Any(op => op.ProductId == productId);

                if (productAlreadyAdded)
                {
                    Console.WriteLine(
                        "This product has already been added to the order.");
                    continue;
                }

                Console.Write("Enter quantity: ");
                string quantityInput = Console.ReadLine()?.Trim();

                if (!int.TryParse(quantityInput, out int quantity))
                {
                    Console.WriteLine("Please enter a valid quantity.");
                    continue;
                }

                if (quantity <= 0)
                {
                    Console.WriteLine(
                        "Quantity must be greater than zero.");
                    continue;
                }

                OrderProduct orderProduct = new OrderProduct
                {
                    ProductId = productId,
                    Quantity = quantity
                };

                newOrder.OrderProducts.Add(orderProduct);

                productAdded = true;

                Console.WriteLine(
                    $"{product.ProductName} was added to the order.");
            }

            if (!productAdded)
            { 
                context.Orders.Remove(newOrder);

                Console.WriteLine(
                    "Order was cancelled because no products were added.");

                return;
            }

            try
            {
                context.SaveChanges();

                Console.WriteLine(
                    $"Order placed successfully. Order ID: {newOrder.OrderId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "An error occurred while placing the order.");
            }
        }

        static void ViewMyOrders()
        {
            Console.WriteLine("\n===== My Orders =====");

            if (loggedInUserId == 0)
            {
                Console.WriteLine("You must log in to view your orders.");
                return;
            }

            try
            {
                var orders = context.Orders
                    .Where(o => o.UserId == loggedInUserId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                if (orders.Count == 0)
                {
                    Console.WriteLine("You have not placed any orders yet.");
                    return;
                }

                foreach (var order in orders)
                {
                    Console.WriteLine(
                        $"Order ID: {order.OrderId}");

                    Console.WriteLine(
                        $"Order Date: {order.OrderDate}");

                    Console.WriteLine("------------------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "An error occurred while retrieving your orders.");
            }
        }

        static void ViewOrderDetails()
        {
            Console.WriteLine("\n===== View Order Details =====");

            if (loggedInUserId == 0)
            {
                Console.WriteLine("You must log in to view order details.");
                return;
            }

            Console.Write("Enter order ID: ");
            string orderIdInput = Console.ReadLine()?.Trim();

            if (!int.TryParse(orderIdInput, out int orderId))
            {
                Console.WriteLine("Please enter a valid order ID.");
                return;
            }

            if (orderId <= 0)
            {
                Console.WriteLine("Order ID must be greater than zero.");
                return;
            }

            try
            {
                Order order = context.Orders
                    .Include(o => o.OrderProducts)
                        .ThenInclude(op => op.Product)
                    .FirstOrDefault(o => o.OrderId == orderId);

                if (order == null)
                {
                    Console.WriteLine("The entered order does not exist.");
                    return;
                }

                if (order.UserId != loggedInUserId)
                {
                    Console.WriteLine("You are not allowed to view this order.");
                    return;
                }

                if (order.OrderProducts.Count == 0)
                {
                    Console.WriteLine("This order does not contain any products.");
                    return;
                }

                Console.WriteLine($"\nOrder ID: {order.OrderId}");
                Console.WriteLine($"Order Date: {order.OrderDate}");
                Console.WriteLine("\nProducts:");

                decimal totalAmount = 0;

                foreach (var orderProduct in order.OrderProducts)
                {
                    decimal subtotal =
                        orderProduct.Product.Price * orderProduct.Quantity;

                    totalAmount += subtotal;

                    Console.WriteLine(
                        $"Product: {orderProduct.Product.ProductName}");

                    Console.WriteLine(
                        $"Price: {orderProduct.Product.Price}");

                    Console.WriteLine(
                        $"Quantity: {orderProduct.Quantity}");

                    Console.WriteLine(
                        $"Subtotal: {subtotal}");

                    Console.WriteLine("------------------------------");
                }

                Console.WriteLine($"Total Amount: {totalAmount}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "An error occurred while retrieving the order details.");
            }
        }

        static void AddReview()
        {
            Console.WriteLine("\n===== Add a Review for an Order =====");

            if (loggedInUserId == 0)
            {
                Console.WriteLine("You must log in before adding a review.");
                return;
            }

            Console.Write("Enter order ID: ");
            string orderIdInput = Console.ReadLine()?.Trim();

            if (!int.TryParse(orderIdInput, out int orderId))
            {
                Console.WriteLine("Please enter a valid order ID.");
                return;
            }

            if (orderId <= 0)
            {
                Console.WriteLine("Order ID must be greater than zero.");
                return;
            }

            try
            {
                Order order = context.Orders
                    .FirstOrDefault(o => o.OrderId == orderId);

                if (order == null)
                {
                    Console.WriteLine("The entered order does not exist.");
                    return;
                }

                if (order.UserId != loggedInUserId)
                {
                    Console.WriteLine("You can only review your own orders.");
                    return;
                }

                bool reviewExists = context.Reviews
                    .Any(r => r.OrderId == orderId);

                if (reviewExists)
                {
                    Console.WriteLine(
                        "A review has already been added for this order.");
                    return;
                }

                Console.Write("Enter rating (1-5): ");
                string ratingInput = Console.ReadLine()?.Trim();

                if (!int.TryParse(ratingInput, out int rating))
                {
                    Console.WriteLine("Please enter a valid rating.");
                    return;
                }

                if (rating < 1 || rating > 5)
                {
                    Console.WriteLine("Rating must be between 1 and 5.");
                    return;
                }

                Console.Write("Enter your comment: ");
                string comment = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(comment))
                {
                    Console.WriteLine("Comment cannot be empty.");
                    return;
                }

                Review newReview = new Review
                {
                    Rating = rating,
                    Comment = comment,
                    OrderId = orderId
                };

                context.Reviews.Add(newReview);
                context.SaveChanges();

                Console.WriteLine("Review added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while adding the review.");
            }
        }

        static void ViewReviewsForProduct()
        {
            Console.WriteLine("\n===== View All Reviews for a Product =====");

            Console.Write("Enter product ID: ");
            string productIdInput = Console.ReadLine()?.Trim();

            if (!int.TryParse(productIdInput, out int productId))
            {
                Console.WriteLine("Please enter a valid product ID.");
                return;
            }

            if (productId <= 0)
            {
                Console.WriteLine("Product ID must be greater than zero.");
                return;
            }

            try
            {
                Product product = context.Products
                    .FirstOrDefault(p => p.ProductId == productId);

                if (product == null)
                {
                    Console.WriteLine("The entered product does not exist.");
                    return;
                }

                var orderProducts = context.OrderProducts
                    .Where(op => op.ProductId == productId)
                    .Include(op => op.Order)
                        .ThenInclude(o => o.Review)
                    .ToList();

                if (orderProducts.Count == 0)
                {
                    Console.WriteLine(
                        "This product has not been included in any orders.");

                    return;
                }

                Console.WriteLine(
                    $"\nProduct: {product.ProductName}");

                Console.WriteLine("\nReviews:");

                bool reviewFound = false;

                foreach (var orderProduct in orderProducts)
                {
                    Review review = orderProduct.Order.Review;

                    if (review != null)
                    {
                        reviewFound = true;

                        Console.WriteLine(
                            $"Order ID: {orderProduct.OrderId}");

                        Console.WriteLine(
                            $"Rating: {review.Rating}/5");

                        Console.WriteLine(
                            $"Comment: {review.Comment}");

                        Console.WriteLine("------------------------------");
                    }
                }

                if (!reviewFound)
                {
                    Console.WriteLine(
                        "This product has no reviews yet.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while retrieving the reviews.");
            }
        }

        static void Logout()
        {
            Console.WriteLine("\n===== Logout =====");

            if (loggedInUserId == 0)
            {
                Console.WriteLine("No user is currently logged in.");
                return;
            }

            loggedInUserId = 0;

            Console.WriteLine("You have been logged out successfully.");
        }
    }
}