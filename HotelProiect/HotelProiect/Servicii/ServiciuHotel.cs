using HotelProiect.Enumuri;
using HotelProiect.Modele;
using HotelProiect.Persistenta;

namespace HotelProiect.Servicii;

public class ServiciuHotel
{
    private readonly IStocareDate stocare;
    private readonly ICalculatorPret calculator;

    private readonly List<Utilizator> utilizatori = new();
    private readonly List<Camera> camere = new();
    private readonly List<Rezervare> rezervari = new();

    public ServiciuHotel(IStocareDate stocare, ICalculatorPret calculator)
    {
        this.stocare = stocare;
        this.calculator = calculator;
    }

    public void IncarcaSauInitializeaza()
    {
        if (stocare.Exista())
        {
            Incarca();
            return;
        }

        InitializeazaDate();
        Salveaza();
    }

    public void InitializeazaDate()
    {
        utilizatori.Clear();
        camere.Clear();
        rezervari.Clear();

        utilizatori.Add(new Utilizator { username = "admin", parola = "admin", rol = RolUtilizator.Admin });
        utilizatori.Add(new Utilizator { username = "client", parola = "client", rol = RolUtilizator.Client });

        camere.Add(new CameraSingle(101, 180m, new[] { "WiFi", "AC" }) { status = StatusCamera.Libera });
        camere.Add(new CameraSingle(102, 170m, new[] { "WiFi" }) { status = StatusCamera.Libera });

        camere.Add(new CameraDubla(201, 240m, new[] { "WiFi", "Balcon" }) { status = StatusCamera.Libera });
        camere.Add(new CameraDubla(202, 260m, new[] { "WiFi", "AC", "Balcon" }) { status = StatusCamera.Libera });

        camere.Add(new CameraSuite(301, 3, 380m, new[] { "WiFi", "AC", "Living" }) { status = StatusCamera.Libera });
        camere.Add(new CameraSuite(302, 4, 420m, new[] { "WiFi", "AC", "Jacuzzi" }) { status = StatusCamera.Libera });
    }

    public Utilizator? Autentifica(string username, string parola)
    {
        return utilizatori.FirstOrDefault(u =>
            u.username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
            u.parola == parola);
    }

    public void AfiseazaCamere()
    {
        Console.WriteLine("=== Camere ===");
        foreach (var c in camere.OrderBy(x => x.numar))
            Console.WriteLine(c);
    }

    public void AfiseazaRezervari()
    {
        Console.WriteLine("=== Rezervari ===");
        if (rezervari.Count == 0)
        {
            Console.WriteLine("Nu exista rezervari.");
            return;
        }

        foreach (var r in rezervari.OrderByDescending(x => x.dataCheckIn))
            Console.WriteLine(r);
    }

    public void AfiseazaCamereDisponibile(DateTime start, DateTime end, int persoane)
    {
        var list = CamereDisponibile(start, end, persoane);

        Console.WriteLine($"=== Disponibile: {start:yyyy-MM-dd} -> {end:yyyy-MM-dd} | persoane={persoane} ===");
        if (list.Count == 0)
        {
            Console.WriteLine("Nu exista camere disponibile.");
            return;
        }

        foreach (var c in list)
            Console.WriteLine(c);
    }

    public List<Camera> CamereDisponibile(DateTime start, DateTime end, int persoane)
    {
        if (end <= start) throw new ArgumentException("Interval invalid.");

        return camere
            .Where(c => c.capacitate >= persoane)
            .Where(c => c.status == StatusCamera.Libera)
            .Where(c => EsteDisponibila(c.numar, start, end))
            .OrderBy(c => c.numar)
            .ToList();
    }

    public Rezervare CreeazaRezervare(
        string nume, string email, string telefon,
        int numarCamera, DateTime checkIn, DateTime checkOut,
        bool micDejun, bool parcare)
    {
        var camera = camere.FirstOrDefault(c => c.numar == numarCamera)
            ?? throw new ArgumentException("Camera nu exista.");

        if (camera.status != StatusCamera.Libera)
            throw new InvalidOperationException("Camera nu este libera (status).");

        if (!EsteDisponibila(numarCamera, checkIn, checkOut))
            throw new InvalidOperationException("Camera nu este disponibila in interval.");

        var client = new Client(nume, email, telefon);
        var rezervare = new Rezervare(client, numarCamera, checkIn, checkOut, micDejun, parcare);

        rezervare.pretTotal = calculator.CalculeazaTotal(camera, rezervare.numarNopti, micDejun, parcare);

        rezervari.Add(rezervare);
        Salveaza();
        return rezervare;
    }

    public void AnuleazaRezervare(string idRezervare)
    {
        if (!Guid.TryParse(idRezervare, out var id))
            throw new ArgumentException("ID invalid.");

        var r = rezervari.FirstOrDefault(x => x.id == id)
            ?? throw new ArgumentException("Rezervare inexistenta.");

        r.status = StatusRezervare.Anulata;
        Salveaza();
    }

    public void SeteazaStatusCamera(int numarCamera, StatusCamera statusNou)
    {
        var c = camere.FirstOrDefault(x => x.numar == numarCamera)
            ?? throw new ArgumentException("Camera nu exista.");

        c.status = statusNou;
        Salveaza();
    }

    public void CheckIn(string idRezervare)
    {
        if (!Guid.TryParse(idRezervare, out var id))
            throw new ArgumentException("ID invalid.");

        var r = rezervari.FirstOrDefault(x => x.id == id)
            ?? throw new ArgumentException("Rezervare inexistenta.");

        if (r.status != StatusRezervare.Activa)
            throw new InvalidOperationException("Rezervarea nu este activa.");

        r.checkInFacut = true;

        var c = camere.FirstOrDefault(x => x.numar == r.numarCamera);
        if (c != null) c.status = StatusCamera.Ocupata;

        Salveaza();
    }

    public void CheckOut(string idRezervare)
    {
        if (!Guid.TryParse(idRezervare, out var id))
            throw new ArgumentException("ID invalid.");

        var r = rezervari.FirstOrDefault(x => x.id == id)
            ?? throw new ArgumentException("Rezervare inexistenta.");

        if (r.status != StatusRezervare.Activa)
            throw new InvalidOperationException("Rezervarea nu este activa.");

        r.checkOutFacut = true;

        var c = camere.FirstOrDefault(x => x.numar == r.numarCamera);
        if (c != null) c.status = StatusCamera.InCuratenie;

        Salveaza();
    }

    private bool EsteDisponibila(int numarCamera, DateTime start, DateTime end)
    {
        return !rezervari.Any(r =>
            r.numarCamera == numarCamera &&
            r.status == StatusRezervare.Activa &&
            r.SeSuprapune(start, end));
    }

    public void Salveaza()
    {
        var date = new DateHotel
        {
            utilizatori = utilizatori.ToList(),
            camere = camere.Select(CatreDto).ToList(),
            rezervari = rezervari.ToList()
        };

        stocare.Salveaza(date);
    }

    public void Incarca()
    {
        try
        {
            var date = stocare.Incarca();

            utilizatori.Clear();
            camere.Clear();
            rezervari.Clear();

            if (date.utilizatori != null)
                utilizatori.AddRange(date.utilizatori);

            foreach (var dto in date.camere)
                camere.Add(DinDto(dto));

            if (date.rezervari != null)
                rezervari.AddRange(date.rezervari);

            // daca nu exista useri in fisier, ii punem default
            if (utilizatori.Count == 0)
            {
                utilizatori.Add(new Utilizator { username = "admin", parola = "admin", rol = RolUtilizator.Admin });
                utilizatori.Add(new Utilizator { username = "client", parola = "client", rol = RolUtilizator.Client });
            }
        }
        catch
        {
            InitializeazaDate();
            Salveaza();
        }
    }

    private static CameraDto CatreDto(Camera c) => new()
    {
        numar = c.numar,
        tip = c.tip.ToString(),
        capacitate = c.capacitate,
        pretBazaNoapte = c.pretBazaNoapte,
        facilitati = c.facilitati.ToList(),
        status = c.status.ToString()
    };

    private static Camera DinDto(CameraDto dto)
    {
        Camera c = dto.tip switch
        {
            "Single" => new CameraSingle(dto.numar, dto.pretBazaNoapte, dto.facilitati),
            "Dubla" => new CameraDubla(dto.numar, dto.pretBazaNoapte, dto.facilitati),
            "Suite" => new CameraSuite(dto.numar, dto.capacitate <= 0 ? 3 : dto.capacitate, dto.pretBazaNoapte, dto.facilitati),
            _ => throw new InvalidOperationException("Tip camera necunoscut")
        };

        if (Enum.TryParse(dto.status, out StatusCamera st))
            c.status = st;
        else
            c.status = StatusCamera.Libera;

        return c;
    }
}
