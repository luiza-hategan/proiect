using HotelProiect.Enumuri;
using HotelProiect.Persistenta;
using HotelProiect.Servicii;
using HotelProiect.Utilitare;
using System.Globalization;

namespace HotelProiect;

internal class Program
{
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

        IStocareDate stocare = new StocareJson("date_hotel.json");
        ICalculatorPret calculator = new CalculatorPretImplicit();
        var hotel = new ServiciuHotel(stocare, calculator);

        hotel.IncarcaSauInitializeaza();

        var utilizator = Login(hotel);
        if (utilizator == null) return;

        if (utilizator.rol == RolUtilizator.Admin)
            MeniuAdmin(hotel);
        else
            MeniuClient(hotel);
    }

    static Modele.Utilizator? Login(ServiciuHotel hotel)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== AUTENTIFICARE ===");
            Console.WriteLine("Conturi demo:");
            Console.WriteLine("  admin / admin");
            Console.WriteLine("  client / client");
            Console.WriteLine("0) Iesire");
            Console.WriteLine();

            string user = Citire.Text("Username: ");
            if (user == "0") return null;

            string pass = Citire.Text("Parola: ");

            var u = hotel.Autentifica(user, pass);
            if (u != null)
            {
                Console.WriteLine($"Bun venit, {u.username}!");
                Citire.Enter();
                return u;
            }

            Console.WriteLine("User/parola gresite.");
            Citire.Enter();
        }
    }

    static void MeniuAdmin(ServiciuHotel hotel)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== MENIU ADMIN ===");
            Console.WriteLine("1) Afiseaza camere");
            Console.WriteLine("2) Seteaza status camera");
            Console.WriteLine("3) Afiseaza rezervari");
            Console.WriteLine("0) Logout");
            Console.WriteLine();

            int opt = Citire.Int("Alege: ", 0, 3);

            try
            {
                if (opt == 0) return;

                if (opt == 1)
                {
                    Console.Clear();
                    hotel.AfiseazaCamere();
                    Citire.Enter();
                }
                else if (opt == 2)
                {
                    Console.Clear();
                    int nr = Citire.Int("Numar camera: ", 1, 9999);
                    Console.WriteLine("1=Libera, 2=Ocupata, 3=InCuratenie, 4=Indisponibila");
                    int st = Citire.Int("Status: ", 1, 4);

                    hotel.SeteazaStatusCamera(nr, (StatusCamera)st);
                    Console.WriteLine("Status actualizat.");
                    Citire.Enter();
                }
                else if (opt == 3)
                {
                    Console.Clear();
                    hotel.AfiseazaRezervari();
                    Citire.Enter();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare: " + ex.Message);
                Citire.Enter();
            }
        }
    }

    static void MeniuClient(ServiciuHotel hotel)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== MENIU CLIENT ===");
            Console.WriteLine("1) Cauta camere disponibile");
            Console.WriteLine("2) Creeaza rezervare");
            Console.WriteLine("3) Check-in (ID rezervare)");
            Console.WriteLine("4) Check-out (ID rezervare)");
            Console.WriteLine("5) Afiseaza rezervari");
            Console.WriteLine("0) Logout");
            Console.WriteLine();

            int opt = Citire.Int("Alege: ", 0, 5);

            try
            {
                if (opt == 0) return;

                if (opt == 1)
                {
                    Console.Clear();
                    Console.WriteLine("Format data: yyyy-MM-dd");
                    DateTime start = Citire.Data("Check-in: ");
                    DateTime end = Citire.Data("Check-out: ");
                    int persoane = Citire.Int("Persoane: ", 1, 10);

                    hotel.AfiseazaCamereDisponibile(start, end, persoane);
                    Citire.Enter();
                }
                else if (opt == 2)
                {
                    Console.Clear();
                    CreeazaRezervare(hotel);
                    Citire.Enter();
                }
                else if (opt == 3)
                {
                    Console.Clear();
                    string id = Citire.Text("ID rezervare: ");
                    hotel.CheckIn(id);
                    Console.WriteLine("Check-in efectuat.");
                    Citire.Enter();
                }
                else if (opt == 4)
                {
                    Console.Clear();
                    string id = Citire.Text("ID rezervare: ");
                    hotel.CheckOut(id);
                    Console.WriteLine("Check-out efectuat.");
                    Citire.Enter();
                }
                else if (opt == 5)
                {
                    Console.Clear();
                    hotel.AfiseazaRezervari();
                    Citire.Enter();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare: " + ex.Message);
                Citire.Enter();
            }
        }
    }

    static void CreeazaRezervare(ServiciuHotel hotel)
    {
        Console.WriteLine("=== Creeaza rezervare ===");
        Console.WriteLine("Format data: yyyy-MM-dd");

        DateTime start = Citire.Data("Check-in: ");
        DateTime end = Citire.Data("Check-out: ");
        int persoane = Citire.Int("Persoane: ", 1, 10);

        var disponibile = hotel.CamereDisponibile(start, end, persoane);
        if (disponibile.Count == 0)
        {
            Console.WriteLine("Nu exista camere disponibile.");
            return;
        }

        Console.WriteLine("Camere disponibile:");
        foreach (var c in disponibile)
            Console.WriteLine(c);

        int nrCamera = Citire.Int("Alege numarul camerei: ", 1, 9999);

        string nume = Citire.Text("Nume client: ");
        string email = Citire.Text("Email: ");
        string telefon = Citire.Text("Telefon: ");

        bool micDejun = Citire.DaNu("Mic dejun? (y/n): ");
        bool parcare = Citire.DaNu("Parcare? (y/n): ");

        var r = hotel.CreeazaRezervare(nume, email, telefon, nrCamera, start, end, micDejun, parcare);

        Console.WriteLine($"Rezervare creata! ID: {r.id}");
        Console.WriteLine($"Total: {r.pretTotal:0.00} RON");
    }
}
