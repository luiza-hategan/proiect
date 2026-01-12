using HotelProiect.Modele;

namespace HotelProiect.Servicii;

public class CalculatorPretImplicit : ICalculatorPret
{
    private const decimal taxaOrasProc = 0.02m;  
    private const decimal tvaProc = 0.09m;       
    private const decimal micDejunNoapte = 35m;   
    private const decimal parcareNoapte = 20m;    

    public decimal CalculeazaTotal(Camera camera, int nopti, bool micDejun, bool parcare)
    {
        decimal costCazare = camera.PretNoapte() * nopti;

        decimal extra = 0;
        if (micDejun) extra += micDejunNoapte * nopti;
        if (parcare) extra += parcareNoapte * nopti;

        decimal subtotal = costCazare + extra;
        
        decimal discount = nopti >= 7 ? subtotal * 0.10m : 0m;
        decimal dupaDiscount = subtotal - discount;

        decimal taxaOras = dupaDiscount * taxaOrasProc;
        decimal tva = dupaDiscount * tvaProc;

        return decimal.Round(dupaDiscount + taxaOras + tva, 2);
    }
}