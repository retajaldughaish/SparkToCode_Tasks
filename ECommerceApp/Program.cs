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
            // TODO: Implement later
        }

        static void Login()
        {
            // TODO: Implement later
        }

        static void AddCategory()
        {
            // TODO: Implement later
        }

        static void AddProduct()
        {
            // TODO: Implement later
        }

        static void ViewAllProducts()
        {
            // TODO: Implement later
        }

        static void PlaceOrder()
        {
            // TODO: Implement later
        }

        static void ViewMyOrders()
        {
            // TODO: Implement later
        }

        static void ViewOrderDetails()
        {
            // TODO: Implement later
        }

        static void AddReview()
        {
            // TODO: Implement later
        }

        static void ViewReviewsForProduct()
        {
            // TODO: Implement later
        }

        static void Logout()
        {
            // TODO: Implement later
        }
    }
}
