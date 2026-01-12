using System.Globalization;

namespace HotelProiect.Utilitare;

public static class Citire
{
    public static void Enter()
    {
        Console.WriteLine();
        Console.Write("Apasa ENTER ca sa continui...");
        Console.ReadLine();
    }

    public static string Text(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
                return s.Trim();

            Console.WriteLine("Valoare invalida. Incearca din nou.");
        }
    }

    public static int Int(string mesaj, int min, int max)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? s = Console.ReadLine();

            if (int.TryParse(s, out int v) && v >= min && v <= max)
                return v;

            Console.WriteLine($"Introdu un numar intre {min} si {max}.");
        }
    }

    public static DateTime Data(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? s = Console.ReadLine();

            if (DateTime.TryParseExact(s, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dt))
                return dt.Date;

            Console.WriteLine("Data invalida. Exemplu: 2026-01-10");
        }
    }

    public static bool DaNu(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            string? s = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (s is "y" or "yes" or "da" or "d") return true;
            if (s is "n" or "no" or "nu") return false;

            Console.WriteLine("Scrie y/n (da/nu).");
        }
    }
}