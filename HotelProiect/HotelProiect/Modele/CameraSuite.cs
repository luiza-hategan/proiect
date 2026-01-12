using HotelProiect.Enumuri;

namespace HotelProiect.Modele;

public sealed class CameraSuite : Camera
{
    public CameraSuite(int numar, int capacitate, decimal pretBazaNoapte, IEnumerable<string> facilitati)
        : base(numar, capacitate, pretBazaNoapte, TipCamera.Suite, facilitati) { }

    public override decimal PretNoapte() => pretBazaNoapte * 1.25m;
}