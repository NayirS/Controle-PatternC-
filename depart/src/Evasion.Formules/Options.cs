namespace Evasion.Formules;

// Partie D : les options sont des decorateurs, elles enveloppent une formule
// au lieu de faire une classe par combinaison
public abstract class OptionFormule : IFormule
{
    protected IFormule _formule;

    public OptionFormule(IFormule formule)
    {
        _formule = formule;
    }

    // par defaut on delegue tout a la formule enveloppee
    public virtual string Description => _formule.Description;
    public int Nuits => _formule.Nuits;
    public int Voyageurs => _formule.Voyageurs;
    public virtual decimal Prix() => _formule.Prix();
}

// + 4 % de ce qu'il y a dessous, arrondi au centime
public class Assurance : OptionFormule
{
    public Assurance(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + assurance";
    public override decimal Prix() => Math.Round(_formule.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero);
}

// + 40 euros par voyageur
public class Transfert : OptionFormule
{
    public Transfert(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + transfert aéroport";
    public override decimal Prix() => _formule.Prix() + 40m * Voyageurs;
}

// nouvelle option : 22 euros par nuit et par voyageur, juste une classe en plus
public class DemiPension : OptionFormule
{
    public DemiPension(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + demi-pension";
    public override decimal Prix() => _formule.Prix() + 22m * Nuits * Voyageurs;
}
