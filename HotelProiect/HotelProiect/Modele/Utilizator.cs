using HotelProiect.Enumuri;

namespace HotelProiect.Modele;

public class Utilizator
{
    public Guid id { get; set; } = Guid.NewGuid();
    public string username { get; set; } = "";
    public string parola { get; set; } = "";
    public RolUtilizator rol { get; set; } = RolUtilizator.Client;

    public override string ToString() => $"{username} ({rol})";
}