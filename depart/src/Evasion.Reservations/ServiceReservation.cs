namespace Evasion.Reservations;

// Partie A.1 : le créateur. Reserver est écrit une seule fois ; la réservation varie selon la sous-classe.
public abstract class ServiceReservation
{
    public string Reserver(string destination, int voyageurs)
    {
        if (voyageurs < 1)
            throw new ArgumentOutOfRangeException(nameof(voyageurs), "Il faut au moins un voyageur.");

        var reservation = CreerReservation(destination, voyageurs);   // pas de new ici
        return $"{reservation.Description} · {reservation.Prix} € · frais de dossier {reservation.FraisDossier} €";
    }

    // La méthode de fabrique : les sous-classes décident
    protected abstract IReservation CreerReservation(string destination, int voyageurs);
}

// Partie A.2 : les créateurs concrets
public class GuichetVol : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationVol(destination, voyageurs);
}

public class GuichetHotel : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationHotel(destination, voyageurs);
}

public class GuichetTrain : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationTrain(destination, voyageurs);
}

// Partie A.3 : ajout du ferry sans modifier le code existant
public class GuichetFerry : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs) =>
        new ReservationFerry(destination, voyageurs);
}
