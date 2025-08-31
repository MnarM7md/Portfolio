namespace projectC_
{
    internal class Program
    {
        static List<(string username, string password)> users = new List<(string, string)>();

        static void Main(string[] args)
        {


            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n\t*******************************************************");
            Console.WriteLine("\t*                                                     *");
            Console.WriteLine("\t*     ███╗   ██╗███████╗██╗    ██╗ ██████╗            *");
            Console.WriteLine("\t*     ████╗  ██║██╔════╝██║    ██║██╔═══██╗           *");
            Console.WriteLine("\t*     ██╔██╗ ██║█████╗  ██║ █╗ ██║██║   ██║           *");
            Console.WriteLine("\t*     ██║╚██╗██║██╔══╝  ██║███╗██║██║   ██║           *");
            Console.WriteLine("\t*     ██║ ╚████║███████╗╚███╔███╔╝╚██████╔╝           *");
            Console.WriteLine("\t*     ╚═╝  ╚═══╝╚══════╝ ╚══╝╚══╝  ╚═════╝            *");
            Console.WriteLine("\t*                                                     *");
            Console.WriteLine("\t*           ***  SIMPLE LOGIN SYSTEM  ***             *");
            Console.WriteLine("\t*                                                     *");
            Console.WriteLine("\t*******************************************************\n");
            Console.ResetColor();



            Console.WriteLine("Simple Login System");
            Console.WriteLine("-------------------");
            

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" ============== Main Menu ============== ");
                Console.WriteLine("1:Create Account");
                Console.WriteLine("2:Login");
                Console.WriteLine("3:View All Users");
                Console.WriteLine("4:EditAccount");
                Console.WriteLine("5:Delete Account");
                Console.WriteLine("5:Delete Account");
                Console.WriteLine("6:Exit");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("Enter Your Choic : ");
                Console.ResetColor();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateAccount();
                        break;
                    case "2":
                        Login();
                        break;
                    case "3":
                        ViewAllUsers();
                        break;
                    case "4":
                        EditAccount();
                        break;
                    case "5":
                        DeleteAccount(); 
                        break;
                    case "6":
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Goodbye!");
                        Console.ResetColor();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice!");
                        Console.ResetColor();
                        break;
                }
            }
        }



        static void CreateAccount()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("New Username: ");
            string newUsername = Console.ReadLine();

            foreach (var user in users)
            {
                if (user.username == newUsername)
                {
                    Console.WriteLine("Username already exists!");
                    return;
                }
            }

            Console.Write("New Password: ");
            string newPassword = Console.ReadLine();
            if (newPassword.Length!<4) 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Passward must be at least 4 digits long.");
                Console.ResetColor();
                return;
            }

            Console.Write("Confirm Password: ");
            string confirm = Console.ReadLine();
            if (newPassword != confirm)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Passwords do not match!");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter Date of Birth: ");
            string birthDate = Console.ReadLine();


            Console.Write("Enter Age: ");
            int age = int.Parse(Console.ReadLine());
            if (age !< 12) 
            { 
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Age must be greater than 12");
                Console.ResetColor();
                return;
            }

            

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            if (!email.Contains("@") || !email.Contains("."))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid email format!");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();
            if (phone.Length!=11) 
            {
               Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Phone number must be 11 digits long!");
                Console.ResetColor();
                return;
            }

            users.Add((newUsername, newPassword));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Account created successfully!");
            Console.ResetColor();

        }
        static void Login()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = Console.ReadLine();

            bool found = false;

            foreach (var user in users)
            {
                if (user.username == username && user.password == password)
                {

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine(new string('*', 50));
                    Console.WriteLine($"Welcome, {username}!");
                    Console.WriteLine("You have logged in successfully.");
                    Console.WriteLine(new string('*', 50));
                    Console.ResetColor();

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid username or password!");
                Console.ResetColor();
            }


        }

        static void ViewAllUsers() 
        {
            if (users.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No users registered yet.");
                Console.ResetColor();
                return;
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Registered Users:");
            Console.ResetColor();
            foreach (var account in users)
            {
                Console.WriteLine($"~ {account.username}");

            }

        }

        static void EditAccount()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Enter Username to Edit: ");
            Console.ResetColor();
            string username = Console.ReadLine();

            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].username == username)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("New Password: ");
                    Console.ResetColor();
                    string newPassword = Console.ReadLine();

                    if (newPassword.Length < 4)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Password must be at least 4 characters.");
                        Console.ResetColor();
                        return;
                    }

                    users[i] = (username, newPassword);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Account updated successfully!");
                    Console.ResetColor();
                    return;
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("User not found.");
            Console.ResetColor();
        }
       
        
        static void DeleteAccount()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("Enter Username to Delete: ");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].username == username && users[i].password == password)
                {
                    users.RemoveAt(i);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Account deleted.");
                    Console.ResetColor();
                    return;
                }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Wrong username or password.");
            Console.ResetColor();
        }
      

            
         
       


    }
}
