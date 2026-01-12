using HotelProiect.Modele;

namespace HotelProiect.Servicii;

public interface ICalculatorPret
{
    decimal CalculeazaTotal(Camera camera, int nopti, bool micDejun, bool parcare);
}