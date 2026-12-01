using System.Security.Cryptography;

int length = 16;
int count = 5;

if (args.Length >= 1 && (!int.TryParse(args[0], out length) || length < 4 || length > 128))
{
    Console.WriteLine("Długość hasła musi być liczbą od 4 do 128");
    return;
}

if (args.Length >= 2 && (!int.TryParse(args[1], out count) || count < 1 || count > 50))
{
    Console.WriteLine("Ilość haseł musi być liczbą od 1 do 50");
    return;
}

const string charset = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-_=+";

Console.WriteLine($"Generowanie {count} haseł o długości {length} znaków \n");
Console.WriteLine($"{"NR",-5} {"HASŁO",-36} {"SIŁA"}");
Console.WriteLine(new string('-', 55));

for (int i = 0; i < count; i++)
{
    string password = GeneratePassword(length, charset);
    string strength = EvaluateStrength(password);
    Console.WriteLine($"{i + 1,-5} {password,-36} {strength}");
}

static string GeneratePassword(int length, string charset)
{
    char[] result = new char[length];

    for (int i = 0; i < length; i++)
    {
        int index = RandomNumberGenerator.GetInt32(charset.Length);
        result[i] = charset[index];
    }

    return new string(result);
}

static string EvaluateStrength(string password)
{
    bool hasLower = false;
    bool hasUpper = false;
    bool hasDigit = false;
    bool hasSpecial = false;

    foreach (char c in password)
    {
        if (char.IsLower(c)) hasLower = true;
        else if (char.IsUpper(c)) hasUpper = true;
        else if (char.IsDigit(c)) hasDigit = true;
        else hasSpecial = true;
    }

    int score = (hasLower ? 1 : 0) + (hasUpper ? 1 : 0) + (hasDigit ? 1 : 0) + (hasSpecial ? 1 : 0);

    if (password.Length >= 16 && score == 4) return "Bardzo silne";
    if (password.Length >= 12 && score >= 3) return "Silne";
    if (password.Length >= 8 && score >= 2) return "Średnie";
    return "Słabe";
}