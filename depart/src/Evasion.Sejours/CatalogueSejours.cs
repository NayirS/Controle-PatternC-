namespace Evasion.Sejours;

// Partie B.3 : le directeur. Il connaît les étapes d'un séjour type, le constructeur fait le reste.
public static class CatalogueSejours
{
    public static Sejour WeekEndARome(ConstructeurSejour constructeur, DateOnly vendredi) =>
        constructeur
            .Vers("Rome")
            .Du(vendredi, vendredi.AddDays(2))
            .Pour(2)
            .AvecHotel("Albergo Roma", 120m)
            .AvecTransport(150m)
            .AvecAssurance()
            .Construire();
}
