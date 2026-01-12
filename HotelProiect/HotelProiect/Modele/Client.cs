namespace HotelProiect.Modele;

public class Client
{
    public Guid id { get; init; } = Guid.NewGuid();
    public string nume { get; init; }
    public string email { get; init; }
    public string telefon { get; init; }

    public Client(string nume, string email, string telefon)
    {
        this.nume = string.IsNullOrWhiteSpace(nume) ? throw new ArgumentException("Nume obligatoriu.") : nume.Trim();
        this.email = string.IsNullOrWhiteSpace(email) ? throw new ArgumentException("Email obligatoriu.") : email.Trim();
        this.telefon = string.IsNullOrWhiteSpace(telefon) ? throw new ArgumentException("Telefon obligatoriu.") : telefon.Trim();
    }
}