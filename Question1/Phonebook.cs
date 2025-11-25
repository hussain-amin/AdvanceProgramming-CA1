class PhoneBook
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Company { get; set; }
    public string? MobileNumber { get; set; }
    public string? Email { get; set; }
    public string? Birthdate { get; set; }


    public PhoneBook(String firstName, string lastName, string company, string mobilenumber, string email, string birthdate)
    {
        this.FirstName = firstName;
        this.LastName = lastName;
        this.Company = company;
        this.MobileNumber = mobilenumber;
        this.Email = email;
        this.Birthdate = birthdate;

    }

    public void Display()
    {
        Console.WriteLine("\n*****Contact Details**********\n");
        Console.WriteLine($"\nName: {FirstName} {LastName}");
        Console.WriteLine($"Company: {Company}");
        Console.WriteLine($"Mobile: {MobileNumber}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Birthdate: {Birthdate}");
        Console.WriteLine("----------------------------------");
    }

    public void DisplaySummary(int index)
    {
        Console.WriteLine($"{index}. {FirstName} {LastName} ({MobileNumber})");
    }


}