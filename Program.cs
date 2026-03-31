using ExoEntity;
using ExoEntity.BoiteOutils;
using ExoEntity.Context;
using ExoEntity.Enums;

int option = 0;

DataContext dc = new DataContext();

Console.WriteLine("Binevenu dans l'appili de gestion des emprunts de livres\n");
UserAffichages.lectureTime();

while (option != (int)OptionsMenu.Quitter)
{
    while (option > (int)OptionsMenu.Quitter || option < (int)OptionsMenu.AfficherStock)
    {
        Console.WriteLine($"{(int)OptionsMenu.AfficherStock}) Afficher le stock");
        Console.WriteLine($"{(int)OptionsMenu.Emprunter_Rendre}) Empruntre ou rendre un livre");
        Console.WriteLine($"{(int)OptionsMenu.HistoriqueEmprunt}) Historique des emprunts");
        Console.WriteLine($"{(int)OptionsMenu.Quitter}) Quitter\n");
        Console.WriteLine($"Entrez un chiffre corespodant à l'action souhaité :");

        try
        {
            option = int.Parse(Console.ReadLine()!);
            Console.Clear();

            if (option > (int)OptionsMenu.Quitter || (int)OptionsMenu.AfficherStock < 1)
            {
                Console.WriteLine("Le chiffre entrez ne corespond à aucune option !!");
                UserAffichages.lectureTime();
            }

        }
        catch (Exception)
        {
            Console.WriteLine("la valeur entrez n'est pas un chiffre");
            UserAffichages.lectureTime();
        }
    }

    if (option == (int)OptionsMenu.AfficherStock)
    {
        Console.WriteLine("Voici la liste de tout les livres disponible à l'emprunt\n");

        FonctionCrud.FetchAllBookSFree(dc);

        UserAffichages.lectureTime();
    }
    else if (option == (int)OptionsMenu.Emprunter_Rendre)
    {

        Console.WriteLine("Taper E pour faire un emprunt et taper R pour rendre un livre : ");
        char action = char.Parse(Console.ReadLine()!);

        if (action == 'E')
        {
            Console.WriteLine("entrez l'id du livre à emprunter:\n");
            int idLivre = int.Parse(Console.ReadLine()!);

            Console.WriteLine("entrez l'id de la bibliothèque ou vous empunter le livre:\n");
            int idBibliotheque = int.Parse(Console.ReadLine()!);

            FonctionCrud.EmprunterLivre(dc, idLivre, idBibliotheque);
            
            Console.WriteLine("le livre à bien été louez, bonne lecture!");
            UserAffichages.lectureTime();
        }
        else if(action == 'R')
        {
            Console.WriteLine("entrez l'id de l'emprunt à supprimer:\n");
            int idEmprunt = int.Parse(Console.ReadLine()!);

            FonctionCrud.RendreLivre(dc, idEmprunt);

            UserAffichages.lectureTime();
        }

    }
    else if (option == (int)OptionsMenu.HistoriqueEmprunt)
    {
        Console.WriteLine("Voici la liste de tout les livres emprunter\n");

        FonctionCrud.FetchAllBookSNotFree(dc);

        UserAffichages.lectureTime();
    }

    option = option != (int)OptionsMenu.Quitter ? 0 : option;
}

Console.WriteLine("Aurevoir et à bientot");