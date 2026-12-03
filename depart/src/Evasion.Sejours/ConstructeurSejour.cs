namespace Evasion.Sejours;

// Partie B.1 : le builder fluide, chaque étape renvoie this pour enchaîner les appels
public class ConstructeurSejour
{
    private string? _destination;
    private DateOnly _depart;
    private DateOnly _retour;
    private int _voyageurs = 1;
    private string? _hotel;
    private decimal _prixNuit = 0m;
    private decimal _prixTransport = 0m;
    private bool _assurance = false;

    public ConstructeurSejour Vers(string destination) { _destination = destination; return this; }

    public ConstructeurSejour Du(DateOnly depart, DateOnly retour)
    {
        _depart = depart;
        _retour = retour;
        return this;
    }

    public ConstructeurSejour Pour(int voyageurs) { _voyageurs = voyageurs; return this; }

    public ConstructeurSejour AvecHotel(string nom, decimal prixNuit)
    {
        _hotel = nom;
        _prixNuit = prixNuit;
        return this;
    }

    public ConstructeurSejour AvecTransport(decimal prixParVoyageur) { _prixTransport = prixParVoyageur; return this; }

    public ConstructeurSejour AvecAssurance() { _assurance = true; return this; }

    // Partie B.2 : on vérifie les règles avant de créer le séjour
    public Sejour Construire()
    {
        if (string.IsNullOrWhiteSpace(_destination))
            throw new InvalidOperationException("Il faut une destination pour construire le séjour.");

        if (_retour <= _depart)
            throw new InvalidOperationException("La date de retour doit être après le départ.");

        return new Sejour(_destination, _depart, _retour, _voyageurs, _hotel, _prixNuit, _prixTransport, _assurance);
    }
}
