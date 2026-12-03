using Evasion.Hebergement.Externe;

namespace Evasion.Hebergement;

// Partie C : adaptateur pour brancher Hotelio sur l'agence
// L'agence parle en IFournisseurHebergement, Hotelio parle en anglais avec des centimes
public class AdaptateurHotelio : IFournisseurHebergement
{
    private HotelioClient _hotelio;

    public AdaptateurHotelio(HotelioClient hotelio)
    {
        _hotelio = hotelio;
    }

    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits)
    {
        var offres = new List<Offre>();

        // Hotelio veut la date en texte
        string dateArrivee = arrivee.ToString("yyyy-MM-dd");

        HotelioHotel[] hotels;
        try
        {
            hotels = _hotelio.Search(ville, dateArrivee, nuits);
        }
        catch (HotelioUnavailableException)
        {
            // si Hotelio est en panne on renvoie juste aucune offre
            return offres;
        }

        foreach (var h in hotels)
        {
            // prix d'une nuit en centimes -> prix total en euros
            decimal total = h.NightlyRateCents * nuits / 100m;
            offres.Add(new Offre(h.Name, total));
        }

        return offres;
    }
}
