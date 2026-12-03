namespace Evasion.Reservations;

// Partie A.3 : le nouveau produit, ajouté sans modifier le code existant
public class ReservationFerry : IReservation
{
    private readonly string _destination;
    private readonly int _voyageurs;

    public ReservationFerry(string destination, int voyageurs)
    {
        _destination = destination;
        _voyageurs = voyageurs;
    }

    public string Description => $"Ferry pour {_destination} · {_voyageurs} voyageur(s)";
    public decimal Prix => 72m * _voyageurs;
    public decimal FraisDossier => 15m;
}

// Le guichet qui vend les billets de ferry : seul endroit qui fait new ReservationFerry
public class GuichetFerry : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationFerry(destination, voyageurs);
}
