using HotelProiect.Modele;

namespace HotelProiect.Persistenta;

public interface IStocareDate
{
    bool Exista();
    void Salveaza(DateHotel date);
    DateHotel Incarca();
}