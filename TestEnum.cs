namespace ConsoleApp4
{
        enum UserRole
        {
            Admin,
            Manager,
            Employee,
            Guest
        }

        class TestEnum
        {
            static void Main()
            {
                UserRole role = UserRole.Manager;

                switch (role)
                {
                    case UserRole.Admin:
                        Console.WriteLine("Welcome Admin! You have full access.");
                        break;

                    case UserRole.Manager:
                        Console.WriteLine("Welcome Manager! You can manage team activities.");
                        break;

                    case UserRole.Employee:
                        Console.WriteLine("Welcome Employee! You can view and update your tasks.");
                        break;

                    case UserRole.Guest:
                        Console.WriteLine("Welcome Guest! You have limited access.");
                        break;

                    default:
                        Console.WriteLine("Unknown role!");
                        break;
                }
                Console.WriteLine($"\nNumeric value of {role} is {(int)role}");
            }
        }
}
