using Foot.Domaine;

// Au débogueur : posez un point d'arrêt (F9) sur chaque ligne marquée 🔴, puis F5.
var nantes = new Equipe("FC Nantes", "Le jeu à la nantaise"); // Q1 : Un objet une instance de la classe équipes
var capitaine = new Joueur("Lafont", 1, nantes);                              // Q6 - lafon connait nantes et nantes connaît lafon
new Joueur("Mohamed", 10, nantes);
new Joueur("Simon", 27, nantes);

// 2. Deux variables, UN SEUL objet : la variable contient une RÉFÉRENCE (comme un pointeur en C).
// Q5 - C'est une copie de nantes
Equipe memeEquipe = nantes;                                                    // 🔴 regarder nantes et memeEquipe
new Joueur("Pallois", 4, memeEquipe);
Console.WriteLine($"nantes a {nantes.Joueurs.Count} joueurs");                 // 4 : on a ajouté via l'autre variable

// 3. Naviguer dans les deux sens.
Console.WriteLine($"{capitaine.Nom} joue à {capitaine.Equipe.Nom}");           // Joueur → Equipe
foreach (Joueur joueur in nantes.Joueurs)                                      // Equipe → Joueurs (liste d'objets)
{
    Console.WriteLine($"   {joueur}");
}

// 4. La règle tient : numéro déjà pris.
try
{
    new Joueur("Imposteur", 10, nantes);                                       // 🔴 F11 pour entrer dans le constructeur
}
catch (InvalidOperationException erreur)
{
    Console.WriteLine($"Refusé : {erreur.Message}");
}

// Kahoot Q15 — affiche le nom de l'équipe grâce à override ToString (Equipe.cs).
Console.WriteLine(nantes);
