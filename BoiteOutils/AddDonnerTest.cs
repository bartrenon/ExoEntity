using ExoEntity.Context;
using ExoEntity.Entities;

namespace ExoEntity.BoiteOutils;

public static class AddDonnerTest
{
    public static bool AddDataTeste() 
    {
        DataContext dc = new DataContext();

        try
        {
            Bibliotheque b = new Bibliotheque();
            b.nom = "bibliDeNivelles";

            Livre l = new Livre();
            Livre l2 = new Livre();

            l.Titre = "bart joue à la ps5";
            l2.Titre = "bart à skibidiland";

            dc.Bibliotheques.Add(b);
            dc.Livre.Add(l);
            dc.Livre.Add(l2);

            dc.SaveChanges();

            return true;
        }
        catch (Exception)
        {

            return false;
        }
    }
}
