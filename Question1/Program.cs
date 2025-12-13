
using System.Text.Json;

class Program
{
    static string dataFile = "C:\\Users\\hussa\\Desktop\\Adv Prog\\20065768 CA1\\Question1\\contacts.json";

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
            Console.WriteLine("6: Search Contact");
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
                case "6":
                    SearchContact(contacts);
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
        while (!IsValidMobile(mobile) || ContactExists(contacts, mobile, null))
        {
            if (!IsValidMobile(mobile))
                Console.WriteLine("Invalid mobile number. Enter exactly 9 digits, digits only, and do not start with 0. Example: 712345678");
            else
                Console.WriteLine("This mobile number already exists! Please use a different one.");
            Console.Write("Mobile Number: ");
            mobile = Console.ReadLine() ?? "";
        }

        Console.Write("Email (example: user@example.com)\nEmail: ");
        string email = Console.ReadLine() ?? "";
        while (!IsValidEmail(email) || ContactExists(contacts, null, email))
        {
            if (!IsValidEmail(email))
                Console.WriteLine("Invalid email address. Enter a valid email like user@example.com");
            else
                Console.WriteLine("This email already exists! Please use a different one.");
            Console.Write("Email: ");
            email = Console.ReadLine() ?? "";
        }

        Console.Write("Birthdate (format: dd/mm/yyyy, year cannot exceed 2025)\nBirthdate: ");
        string birthdate = Console.ReadLine() ?? "";
        while (!IsValidBirthdate(birthdate))
        {
            Console.WriteLine("Invalid birthdate. Use format dd/mm/yyyy and year must be 2025 or earlier. Example: 25/12/2000");
            Console.Write("Birthdate: ");
            birthdate = Console.ReadLine() ?? "";
        }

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

            Console.WriteLine("\n*****To keep a value unchanged, just press Enter.\n");

            Console.Write($"First Name ({contact.FirstName}) - Press Enter to skip: ");
            string? newFirst = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newFirst))
            {
                contact.FirstName = newFirst;
            }

            Console.Write($"Last Name ({contact.LastName}) - Press Enter to skip: ");
            string? newLast = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newLast)) 
            {
                contact.LastName = newLast;
            }

            Console.Write($"Company ({contact.Company}) - Press Enter to skip: ");
            string? newCompany = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newCompany)) 
            {
                contact.Company = newCompany;
            }

            Console.Write($"Mobile Number ({contact.MobileNumber}) - Press Enter to skip: ");
            string? newMobile = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newMobile)) 
            {
                // keep asking until valid or user leaves blank to cancel change
                while (!IsValidMobile(newMobile) || (newMobile != contact.MobileNumber && ContactExists(contacts, newMobile, null)))
                {
                    if (!IsValidMobile(newMobile))
                        Console.WriteLine("Invalid mobile number. Enter exactly 9 digits, digits only, and do not start with 0. Example: 712345678");
                    else
                        Console.WriteLine("This mobile number already exists! Please use a different one.");
                    Console.Write($"Mobile Number ({contact.MobileNumber}) - Press Enter to skip: ");
                    newMobile = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(newMobile)) break;
                }
                if (!string.IsNullOrWhiteSpace(newMobile) && IsValidMobile(newMobile))
                {
                    contact.MobileNumber = newMobile;
                }
            }

            Console.Write($"Email ({contact.Email}) - Press Enter to skip: ");
            string? newEmail = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newEmail)) 
            {
                while (!IsValidEmail(newEmail) || (newEmail != contact.Email && ContactExists(contacts, null, newEmail)))
                {
                    if (!IsValidEmail(newEmail))
                        Console.WriteLine("Invalid email address. Enter a valid email like user@example.com");
                    else
                        Console.WriteLine("This email already exists! Please use a different one.");
                    Console.Write($"Email ({contact.Email}) - Press Enter to skip: ");
                    newEmail = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(newEmail)) break;
                }
                if (!string.IsNullOrWhiteSpace(newEmail) && IsValidEmail(newEmail))
                {
                    contact.Email = newEmail;
                }
            }

            Console.Write($"Birthdate ({contact.Birthdate}) - Press Enter to skip: ");
            string? newBirth = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newBirth))
            {
                while (!IsValidBirthdate(newBirth))
                {
                    Console.WriteLine("Invalid birthdate. Use format dd/mm/yyyy and year must be 2025 or earlier. Example: 25/12/2000");
                    Console.Write($"Birthdate ({contact.Birthdate}) - Press Enter to skip: ");
                    newBirth = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(newBirth)) break;
                }
                if (!string.IsNullOrWhiteSpace(newBirth) && IsValidBirthdate(newBirth))
                {
                    contact.Birthdate = newBirth;
                }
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
            var contact = contacts[index - 1];
            Console.WriteLine($"\nYou are about to delete: {contact.FirstName} {contact.LastName} ({contact.Email})");
            Console.Write("Are you sure? (yes/no): ");
            string? confirmation = Console.ReadLine()?.ToLower();
            
            if (confirmation == "yes" || confirmation == "y")
            {
                contacts.RemoveAt(index - 1);
                Console.WriteLine("Contact deleted successfully!");
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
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

    static bool IsValidBirthdate(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        string s = input.Trim();
        
        // Check format dd/mm/yyyy
        if (!System.Text.RegularExpressions.Regex.IsMatch(s, @"^\d{2}/\d{2}/\d{4}$"))
            return false;
        
        string[] parts = s.Split('/');
        if (!int.TryParse(parts[0], out int day) || !int.TryParse(parts[1], out int month) || !int.TryParse(parts[2], out int year))
            return false;
        
        // Year cannot exceed 2025
        if (year > 2025)
            return false;
        
        // Valid day range
        if (day < 1 || day > 31)
            return false;
        
        // Valid month range
        if (month < 1 || month > 12)
            return false;
        
        return true;
    }

    static void SearchContact(List<PhoneBook> contacts)
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts to search.");
            return;
        }

        Console.WriteLine("\n===== SEARCH CONTACT =====");
        Console.WriteLine("1: Search by Name");
        Console.WriteLine("2: Search by Phone Number");
        Console.Write("Select search option: ");
        string? searchChoice = Console.ReadLine();

        List<PhoneBook> results = new List<PhoneBook>();

        if (searchChoice == "1")
        {
            Console.Write("Enter name to search (first or last name): ");
            string? searchTerm = Console.ReadLine()?.ToLower();
            
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                results = contacts.FindAll(c => 
                    c.FirstName.ToLower().Contains(searchTerm) || 
                    c.LastName.ToLower().Contains(searchTerm)
                );
            }
        }
        else if (searchChoice == "2")
        {
            Console.Write("Enter phone number to search: ");
            string? searchTerm = Console.ReadLine();
            
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                results = contacts.FindAll(c => c.MobileNumber.Contains(searchTerm));
            }
        }
        else
        {
            Console.WriteLine("Invalid search option.");
            return;
        }

        if (results.Count == 0)
        {
            Console.WriteLine("No contacts found.");
        }
        else
        {
            Console.WriteLine($"\n===== SEARCH RESULTS ({results.Count} found) =====");
            for (int i = 0; i < results.Count; i++)
            {
                int originalIndex = contacts.IndexOf(results[i]) + 1;
                Console.WriteLine($"{i + 1}. {results[i].FirstName} {results[i].LastName} ({results[i].MobileNumber})");
            }
        }
    }

    static bool ContactExists(List<PhoneBook> contacts, string? mobile, string? email)
    {
        foreach (var contact in contacts)
        {
            if (!string.IsNullOrWhiteSpace(mobile) && contact.MobileNumber == mobile)
                return true;
            if (!string.IsNullOrWhiteSpace(email) && contact.Email == email)
                return true;
        }
        return false;
    }
}