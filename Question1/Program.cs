
using System.Text.Json;

class Program
{
    static string dataFile = "contacts.json";

    static void Main()
    {
        List<PhoneBook> contacts = LoadContacts();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n===== MAIN MENU =====");
            Console.WriteLine("1: Add Contact");
            Console.WriteLine("2: Show All Contacts");
            Console.WriteLine("3: Show Contact Details");
            Console.WriteLine("4: Update Contact");
            Console.WriteLine("5: Delete Contact");
            Console.WriteLine("0: Exit");
            Console.Write("Select an option: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddContact(contacts);
                    SaveContacts(contacts);
                    break;
                case "2":
                    ShowAllContacts(contacts);
                    break;
                case "3":
                    ShowContactDetails(contacts);
                    break;
                case "4":
                    UpdateContact(contacts);
                    SaveContacts(contacts);
                    break;
                case "5":
                    DeleteContact(contacts);
                    SaveContacts(contacts);
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Exiting program...");
                    break;
                default:
                    Console.WriteLine("Invalid choice, try again!");
                    break;
            }
        }
    }

    static void AddContact(List<PhoneBook> contacts)
    {
        Console.Write("First Name: ");
        string first = Console.ReadLine() ?? "";

        Console.Write("Last Name: ");
        string last = Console.ReadLine() ?? "";

        Console.Write("Company: ");
        string company = Console.ReadLine() ?? "";

        Console.Write("Mobile Number (9 digits, cannot start with 0). Example: 712345678\nMobile Number: ");
        string mobile = Console.ReadLine() ?? "";
        // enforce non-zero, 9-digit, positive number
        while (!IsValidMobile(mobile))
        {
            Console.WriteLine("Invalid mobile number. Enter exactly 9 digits, digits only, and do not start with 0. Example: 712345678");
            Console.Write("Mobile Number: ");
            mobile = Console.ReadLine() ?? "";
        }

        Console.Write("Email (example: user@example.com)\nEmail: ");
        string email = Console.ReadLine() ?? "";
        while (!IsValidEmail(email))
        {
            Console.WriteLine("Invalid email address. Enter a valid email like user@example.com");
            Console.Write("Email: ");
            email = Console.ReadLine() ?? "";
        }

        Console.Write("Birthdate: ");
        string birthdate = Console.ReadLine() ?? "";

        contacts.Add(new PhoneBook(first, last, company, mobile, email, birthdate));
        Console.WriteLine("Contact added successfully!\n");
    }

    static void ShowAllContacts(List<PhoneBook> contacts)
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts available.");
            return;
        }

        Console.WriteLine("\n===== CONTACT LIST =====");
        for (int i = 0; i < contacts.Count; i++)
        {
            contacts[i].DisplaySummary(i + 1);
        }
    }

    static void ShowContactDetails(List<PhoneBook> contacts)
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts to show.");
            return;
        }

        ShowAllContacts(contacts);
        Console.Write("Enter index number to view details: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= contacts.Count)
        {
            contacts[index - 1].Display();
        }
        else
        {
            Console.WriteLine("Invalid contact number.");
        }
    }

    static void UpdateContact(List<PhoneBook> contacts)
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts to update.");
            return;
        }

        ShowAllContacts(contacts);
        Console.Write("Enter serial number of contact to update: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= contacts.Count)
        {
            var contact = contacts[index - 1];

            Console.WriteLine("Leave field blank to keep existing value.");

            Console.Write($"First Name ({contact.FirstName}): ");
            string? newFirst = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newFirst))
            {
                contact.FirstName = newFirst;
            }

            Console.Write($"Last Name ({contact.LastName}): ");
            string? newLast = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newLast)) 
            {
                contact.LastName = newLast;
            }

            Console.Write($"Company ({contact.Company}): ");
            string? newCompany = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newCompany)) 
            {
                contact.Company = newCompany;
            }

            Console.Write($"Mobile Number ({contact.MobileNumber}): ");
            string? newMobile = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newMobile)) 
            {
                // keep asking until valid or user leaves blank to cancel change
                while (!IsValidMobile(newMobile))
                {
                    Console.WriteLine("Invalid mobile number. Enter exactly 9 digits, digits only, and do not start with 0. Example: 712345678\nOr leave blank to keep existing.");
                    Console.Write($"Mobile Number ({contact.MobileNumber}): ");
                    newMobile = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(newMobile)) break;
                }
                if (!string.IsNullOrWhiteSpace(newMobile) && IsValidMobile(newMobile))
                {
                    contact.MobileNumber = newMobile;
                }
            }

            Console.Write($"Email ({contact.Email}): ");
            string? newEmail = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newEmail)) 
            {
                while (!IsValidEmail(newEmail))
                {
                    Console.WriteLine("Invalid email address. Enter a valid email like user@example.com or leave blank to keep existing.");
                    Console.Write($"Email ({contact.Email}): ");
                    newEmail = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(newEmail)) break;
                }
                if (!string.IsNullOrWhiteSpace(newEmail) && IsValidEmail(newEmail))
                {
                    contact.Email = newEmail;
                }
            }

            Console.Write($"Birthdate ({contact.Birthdate}): ");
            string? newBirth = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newBirth))
            {
                contact.Birthdate = newBirth;

            }
            
            Console.WriteLine("Contact updated successfully!");
        }
        else
        {
            Console.WriteLine("Invalid contact number.");
        }
    }

    static void DeleteContact(List<PhoneBook> contacts)
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("\nNo contacts to delete.");
            return;
        }

        ShowAllContacts(contacts);
        Console.Write("\nEnter contact number to delete: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= contacts.Count)
        {
            contacts.RemoveAt(index - 1);
            Console.WriteLine("Contact deleted successfully!");
        }
        else
        {
            Console.WriteLine("Invalid contact number.");
        }
    }

    static void SaveContacts(List<PhoneBook> contacts)
    {
        string jsonContent = JsonSerializer.Serialize(contacts, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(dataFile, jsonContent);
    }

    static List<PhoneBook> LoadContacts()
    {
        if (File.Exists(dataFile))
        {
            string jsonContent = File.ReadAllText(dataFile);
            List<PhoneBook>? loadedContacts = JsonSerializer.Deserialize<List<PhoneBook>>(jsonContent);
            return loadedContacts ?? new List<PhoneBook>();
        }
        return new List<PhoneBook>();
    }

    static bool IsValidMobile(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string s = input.Trim();
        // must be exactly 9 characters
        if (s.Length != 9) return false;
        // must be all digits and not start with '0'
        if (s[0] == '0') return false;
        foreach (char c in s)
        {
            if (c < '0' || c > '9') return false;
        }
        return true;
    }

    static bool IsValidEmail(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        try
        {
            var addr = new System.Net.Mail.MailAddress(input!.Trim());
            return addr.Address == input.Trim();
        }
        catch
        {
            return false;
        }
    }
}