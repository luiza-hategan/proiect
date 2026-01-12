namespace HotelProiect.Modele;

public class DateHotel
{
    public List<Utilizator> utilizatori { get; set; } = new();
    public List<CameraDto> camere { get; set; } = new();
    public List<Rezervare> rezervari { get; set; } = new();
}

public class CameraDto
{
    public int numar { get; set; }
    public string tip { get; set; } = "";
    public int capacitate { get; set; }
    public decimal pretBazaNoapte { get; set; }
    public List<string> facilitati { get; set; } = new();

    public string status { get; set; } = "Libera";
}