using HotelProiect.Enumuri;

namespace HotelProiect.Modele;

public sealed class CameraDubla : Camera
{
    public CameraDubla(int numar, decimal pretBazaNoapte, IEnumerable<string> facilitati)
        : base(numar, 2, pretBazaNoapte, TipCamera.Dubla, facilitati) { }

    public override decimal PretNoapte() => pretBazaNoapte * 1.10m;
}