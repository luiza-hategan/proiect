using HotelProiect.Enumuri;

namespace HotelProiect.Modele;

public abstract class Camera
{
    public int numar { get; init; }
    public int capacitate { get; init; }
    public decimal pretBazaNoapte { get; init; }
    public TipCamera tip { get; init; }
    public List<string> facilitati { get; init; } = new();

    
    public StatusCamera status { get; set; } = StatusCamera.Libera;

    protected Camera(int numar, int capacitate, decimal pretBazaNoapte, TipCamera tip, IEnumerable<string> facilitati)
    {
        if (numar <= 0) throw new ArgumentException("Numar camera invalid.");
        if (capacitate <= 0) throw new ArgumentException("Capacitate invalida.");
        if (pretBazaNoapte <= 0) throw new ArgumentException("Pret invalid.");

        this.numar = numar;
        this.capacitate = capacitate;
        this.pretBazaNoapte = pretBazaNoapte;
        this.tip = tip;
        this.facilitati = facilitati?.ToList() ?? new List<string>();
    }

    
    public abstract decimal PretNoapte();

    public override string ToString()
    {
        string f = facilitati.Count == 0 ? "-" : string.Join(", ", facilitati);
        return $"Nr {numar} | {tip} | status={status} | cap={capacitate} | pret/noapte={PretNoapte():0.00} | {f}";
    }
}