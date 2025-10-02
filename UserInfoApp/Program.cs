using UserInfoApp;

class Program
{
    static void Main(string[] args)
    {
        UserManager userManager = new UserManager();
        bool running = true;

        Console.WriteLine("╔════════════════════════════════════════╗");
        Console.WriteLine("║   User Information Management System   ║");
        Console.WriteLine("╚════════════════════════════════════════╝");

        while (running)
        {
            DisplayMenu();
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddNewUser(userManager);
                    break;
                case "2":
                    userManager.DisplayAllUsers();
                    break;
                case "3":
                    ViewUserDetails(userManager);
                    break;
                case "4":
                    Console.WriteLine("\nThank you for using the User Information Management System!");
                    running = false;
                    break;
                default:
                    Console.WriteLine("\n✗ Invalid choice. Please try again.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n┌────────────────────────────────────────┐");
        Console.WriteLine("│              MAIN MENU                 │");
        Console.WriteLine("├────────────────────────────────────────┤");
        Console.WriteLine("│  1. Add User                           │");
        Console.WriteLine("│  2. View All Users                     │");
        Console.WriteLine("│  3. View User Details                  │");
        Console.WriteLine("│  4. Exit                               │");
        Console.WriteLine("└────────────────────────────────────────┘");
        Console.Write("\nEnter your choice (1-4): ");
    }

    static void AddNewUser(UserManager userManager)
    {
        Console.WriteLine("\n┌────────────────────────────────────────┐");
        Console.WriteLine("│           ADD NEW USER                 │");
        Console.WriteLine("└────────────────────────────────────────┘");

        Console.Write("\nEnter Name: ");
        string? name = Console.ReadLine();

        Console.Write("Enter Email: ");
        string? email = Console.ReadLine();

        Console.Write("Enter Phone: ");
        string? phone = Console.ReadLine();

        Console.Write("Enter Age: ");
        string? ageInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || 
            string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(ageInput))
        {
            Console.WriteLine("\n✗ All fields are required. User not added.");
            return;
        }

        if (!int.TryParse(ageInput, out int age) || age <= 0 || age > 150)
        {
            Console.WriteLine("\n✗ Invalid age. Please enter a valid number between 1 and 150.");
            return;
        }

        User newUser = new User(name, email, phone, age);
        userManager.AddUser(newUser);
    }

    static void ViewUserDetails(UserManager userManager)
    {
        if (userManager.GetUserCount() == 0)
        {
            Console.WriteLine("\nNo users found.");
            return;
        }

        Console.WriteLine("\n┌────────────────────────────────────────┐");
        Console.WriteLine("│         VIEW USER DETAILS              │");
        Console.WriteLine("└────────────────────────────────────────┘");

        Console.Write($"\nEnter user number (1-{userManager.GetUserCount()}): ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int userNumber) && userNumber > 0)
        {
            userManager.DisplayUser(userNumber - 1);
        }
        else
        {
            Console.WriteLine("\n✗ Invalid user number.");
        }
    }
}
