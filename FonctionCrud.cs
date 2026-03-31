using ExoEntity.Context;
using ExoEntity.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExoEntity;
public class FonctionCrud
{
    internal static void FetchAllBookSFree(DataContext dc) 
    {

        IEnumerable<Livre> livresDisponibles = dc.Livre
             .Where(l => !dc.Emprunts.Any(e => e.IdLivre == l.Id))
             .ToList();

        foreach (var livre in livresDisponibles)
        {
            Console.WriteLine($"{livre.Id} - {livre.Titre}");
        }
    }

    internal static void FetchAllBookSNotFree(DataContext dc)
    {

        IEnumerable<Emprunt> historique = dc.Emprunts
        .Include(e => e.Livre)
        .Include(e => e.Bibliotheque)
        .ToList();

        foreach (var emprunt in historique)
        {
            Console.WriteLine(
                $"{emprunt.Id}) Le {emprunt.DateEmprunt:dd/MM/yyyy}, le livre \"{emprunt.Livre.Titre}\" a été emprunté par la bibliothèque \"{emprunt.Bibliotheque.nom}\"."
            );
        }
    }

    internal static void EmprunterLivre(DataContext dc,int idLivre, int idBibli)
    {
        Emprunt e = new Emprunt();

        e.IdLivre = idLivre;
        e.IdBibliotheque = idBibli;

        dc.Emprunts.Add(e);
        dc.SaveChanges();
    }

    internal static void RendreLivre(DataContext dc, int idEmprunt)
    {
        Emprunt emprunt = dc.Emprunts.First(e => e.Id == idEmprunt);

        if (emprunt is not null)
        {
            dc.Emprunts.Remove(emprunt);
            dc.SaveChanges();
            Console.WriteLine("le livre est bien rendu merci !!\n");
        }
        else
        {
            Console.WriteLine("Aucun emprunt ne corespond à cette id !!\n");
        }
    }
}
