using HotelProiect.Enumuri;

namespace HotelProiect.Modele;

public class Rezervare
{
    public Guid id { get; init; } = Guid.NewGuid();

    public Guid idClient { get; init; }
    public string numeClient { get; init; } = "";
    public string emailClient { get; init; } = "";
    public string telefonClient { get; init; } = "";

    public int numarCamera { get; init; }
    public DateTime dataCheckIn { get; init; }
    public DateTime dataCheckOut { get; init; }
    public int numarNopti { get; init; }

    public bool micDejun { get; init; }
    public bool parcare { get; init; }

    public StatusRezervare status { get; set; } = StatusRezervare.Activa;
    public decimal pretTotal { get; set; }

    public bool checkInFacut { get; set; } = false;
    public bool checkOutFacut { get; set; } = false;

    public Rezervare(Client client, int numarCamera, DateTime checkIn, DateTime checkOut, bool micDejun, bool parcare)
    {
        if (checkOut <= checkIn)
            throw new ArgumentException("Check-out trebuie sa fie dupa check-in.");

        idClient = client.id;
        numeClient = client.nume;
        emailClient = client.email;
        telefonClient = client.telefon;

        this.numarCamera = numarCamera;
        dataCheckIn = checkIn.Date;
        dataCheckOut = checkOut.Date;

        numarNopti = (dataCheckOut - dataCheckIn).Days;
        if (numarNopti <= 0)
            throw new ArgumentException("Interval invalid.");

        this.micDejun = micDejun;
        this.parcare = parcare;
    }

    public bool SeSuprapune(DateTime start, DateTime end)
    {
        start = start.Date;
        end = end.Date;
        return start < dataCheckOut && end > dataCheckIn;
    }

    public override string ToString()
    {
        string ci = checkInFacut ? "DA" : "NU";
        string co = checkOutFacut ? "DA" : "NU";
        return $"{id} | Camera {numarCamera} | {dataCheckIn:yyyy-MM-dd}->{dataCheckOut:yyyy-MM-dd} ({numarNopti} nopti) | {status} | CI={ci} CO={co} | Total={pretTotal:0.00} | {numeClient}";
    }
}
