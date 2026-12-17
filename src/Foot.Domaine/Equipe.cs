namespace Foot.Domaine;

// Une équipe et ses joueurs : relation 1 → *, navigable dans les deux sens (binavigable).
// Kahoot Q1 — Equipe est une CLASSE (le plan) ; chaque new Equipe(…) crée un OBJET (une instance).
public class Equipe
{
    // Champs privés : l'état de l'objet. Personne, hors de la classe, ne peut les modifier directement.
    // Q11 — private : seul le code de la classe Equipe peut utiliser _joueurs.
    private readonly string _nom;
    private readonly string _devise;
    private readonly List<Joueur> _joueurs;

    // Constructeur par défaut : c'est lui qui crée la liste (sans lui, _joueurs vaudrait null).
    // Q3 - Sans nom
    public Equipe()
    {
        _nom = "Sans nom";
        _devise = "";
        _joueurs = [];
    }

    // Q4 - Appelle le contructeur par défaut
    public Equipe(string nom, string devise) : this()
    {
        _nom = nom;
        _devise = devise;
    }

    // Propriétés en lecture seule (un get, pas de set) : on observe l'objet sans pouvoir le casser.
    // Q2 : Ne compile pas Nom est en lecture seule
    public string Nom { get { return _nom; } }
    public string Devise { get { return _devise; } }

    // On donne la liste sous la forme IReadOnlyList : on peut la lire et la parcourir, pas y ajouter.
    // Q8 — nantes.Joueurs.Add(…) ne compile pas : IReadOnlyList n'a pas de Add.
    public IReadOnlyList<Joueur> Joueurs { get { return _joueurs; } }

    // Règle métier : deux joueurs d'une même équipe n'ont pas le même numéro.
    // internal : seul le projet Foot.Domaine peut l'appeler.
    // La seule porte d'entrée dans l'équipe est donc le constructeur de Joueur.
    // Q7 — internal : Foot.Tests ne peut pas appeler AjouterJoueur 
    internal void AjouterJoueur(Joueur joueur)
    {
        foreach (Joueur deja in _joueurs)
        {
            if (deja.Numero == joueur.Numero)
            {
                // Q9 — numéro déjà pris : InvalidOperationException.
                throw new InvalidOperationException($"Le numéro {joueur.Numero} est déjà pris dans {_nom}.");
            }
        }

        _joueurs.Add(joueur);
    }

    // Q15 — override : Equipe redéfinit ToString ; Console.WriteLine(nantes) l'utilise.
    public override string ToString()
    {
        return $"{_nom} « {_devise} » ({_joueurs.Count} joueurs)";
    }
}
