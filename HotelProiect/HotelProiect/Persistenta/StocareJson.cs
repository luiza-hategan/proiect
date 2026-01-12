using System.Text.Json;
using HotelProiect.Modele;

namespace HotelProiect.Persistenta;

public class StocareJson : IStocareDate
{
    private readonly string caleFisier;
    private readonly JsonSerializerOptions optiuni = new() { WriteIndented = true };

    public StocareJson(string caleFisier)
    {
        this.caleFisier = caleFisier;
    }

    public bool Exista() => File.Exists(caleFisier);

    public void Salveaza(DateHotel date)
    {
        string json = JsonSerializer.Serialize(date, optiuni);
        File.WriteAllText(caleFisier, json);
    }

    public DateHotel Incarca()
    {
        if (!Exista()) return new DateHotel();

        string json = File.ReadAllText(caleFisier);
        var date = JsonSerializer.Deserialize<DateHotel>(json, optiuni);
        return date ?? new DateHotel();
    }
}