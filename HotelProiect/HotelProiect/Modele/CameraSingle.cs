using HotelProiect.Enumuri;

namespace HotelProiect.Modele;

public sealed class CameraSingle : Camera
{
    public CameraSingle(int numar, decimal pretBazaNoapte, IEnumerable<string> facilitati)
        : base(numar, 1, pretBazaNoapte, TipCamera.Single, facilitati) { }

    public override decimal PretNoapte() => pretBazaNoapte;
}