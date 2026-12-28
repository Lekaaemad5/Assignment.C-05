using System;

class Program
{
    static void Main()
    {
        Member member = new Member();

        // Member ID
        // The entered ID must:
        // Be a valid integer.
        // Be greater than 0.
        // If the entered value is invalid, ask the user to enter it again.
        while (true)
        {
            Console.Write("Enter Id: ");
            string text = Console.ReadLine();

            int id;
            if (int.TryParse(text, out id) == true && id > 0)
            {
                member.Id = id;
                break;
            }

            Console.WriteLine("Invalid Id. Enter a whole number greater than 0.");
        }
        Console.WriteLine("----------------------------------------");

        // Member Name
        // The entered name must:
        // Not null
        // If the entered value is invalid, ask the user to enter it again.
        while (true)
        {
            Console.Write("Enter Name: ");
            string text = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(text) == false)
            {
                member.Name = text;
                break;
            }

            Console.WriteLine("Invalid Name. The name can not be empty.");
        }
        Console.WriteLine("----------------------------------------");

        // Member Age
        // The entered age must:
        // Be a valid integer.
        // Be between 16 and 50.
        // If the entered value is invalid, ask the user to enter it again.
        while (true)
        {
            Console.Write("Enter Age: ");
            string text = Console.ReadLine();

            int age;
            if (int.TryParse(text, out age) == true && age >= 16 && age <= 50)
            {
                member.Age = age;
                break;
            }

            Console.WriteLine("Invalid Age. Age must be a number between 16 and 50.");
        }
        Console.WriteLine("----------------------------------------");

        // Member Gender
        // Display the following menu:
        // Choose Gender:
        // 1. Male
        // 2. Female
        // The application should:
        // Accept only valid choices.
        while (true)
        {
            Console.WriteLine("Choose Gender:");
            Console.WriteLine("1. Male");
            Console.WriteLine("2. Female");
            Console.Write("Choice: ");

            string text = Console.ReadLine();

            int choice;
            if (int.TryParse(text, out choice) == true)
            {
                if (choice == 1)
                {
                    member.Gender = Gender.Male;
                    break;
                }
                else if (choice == 2)
                {
                    member.Gender = Gender.Female;
                    break;
                }
            }

            Console.WriteLine("Invalid choice. Enter 1 for Male or 2 for Female.");
        }
        Console.WriteLine("----------------------------------------");

        // Membership Type
        // Display the following menu:
        // Choose Membership Type:
        // 1. Standard
        // 2. Premium
        // The application should:
        // Accept only valid choices.
        // Store the selected membership type.
        while (true)
        {
            Console.WriteLine("Choose Membership Type:");
            Console.WriteLine("1. Standard");
            Console.WriteLine("2. Premium");
            Console.Write("Choice: ");

            string text = Console.ReadLine();

            int choice;
            if (int.TryParse(text, out choice) == true)
            {
                if (choice == 1)
                {
                    member.MembershipType = MembershipType.Standard;
                    break;
                }
                else if (choice == 2)
                {
                    member.MembershipType = MembershipType.Premium;
                    break;
                }
            }

            Console.WriteLine("Invalid choice. Enter 1 for Standard or 2 for Premium.");
        }
        Console.WriteLine("----------------------------------------");

        // Note: The user should not enter the membership price manually.
        if (member.MembershipType == MembershipType.Standard)
        {
            member.MembershipPrice = 500;
        }
        else
        {
            member.MembershipPrice = 700;
        }

        // After successfully entering all member information:
        // Display the member details in a well-formatted output.
        Console.WriteLine("===== Member Data =====");
        Console.WriteLine("Id: " + member.Id);
        Console.WriteLine("Name: " + member.Name);
        Console.WriteLine("Age: " + member.Age);
        Console.WriteLine("Gender: " + member.Gender.ToString().ToLower());
        Console.WriteLine("Membership: " + member.MembershipType);
        Console.WriteLine("Membership Price: " + member.MembershipPrice);
    }
}

// Create Member Type
// Create a type named Member that contains the following fields:
// Id
// Name
// Age
// Gender
// MembershipType
// MembershipPrice
class Member
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public Gender Gender { get; set; }
    public MembershipType MembershipType { get; set; }
    public decimal MembershipPrice { get; set; }
}

enum Gender
{
    Male = 1,
    Female = 2
}

enum MembershipType
{
    Standard = 1,
    Premium = 2
}
