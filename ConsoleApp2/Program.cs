using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("login tjek");
        Console.Write("Indtast dit brugernavn: ");
        string username = Console.ReadLine() ?? string.Empty;
        Console.Write("Indtast dit kodeord: ");
        string password = Console.ReadLine() ?? string.Empty;
        Console.Write("Indtast dit IDnummer: ");
        uint userId = 0;
        uint.TryParse(Console.ReadLine(), out userId);
        bool isAdmin = userId > 65536; bool validUsername = username.Length >= 3; bool hasSpecialChar = password.Contains("$") || password.Contains("|") || password.Contains("@"); bool validPassword = hasSpecialChar && ((isAdmin && password.Length >= 20) || (!isAdmin && password.Length >= 16));
        Console.WriteLine();
        Console.WriteLine($"administrator: {isAdmin}");
        Console.WriteLine($"Brugernavnet er godkendt: {validUsername}");
        Console.WriteLine($"Adgangskoden er godkendt: {validPassword}");
    }
}