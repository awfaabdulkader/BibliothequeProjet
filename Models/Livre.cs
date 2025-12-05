using System;
namespace BibliothequeProjet.Models;
public class Livre:Document{
    public int NombrePages{get;set;}
    public Livre(string t,string a,int y,int p):base(t,a,y){NombrePages=p;}
    public override void AfficherDetails()=>Console.WriteLine($"[Livre] {Titre} - {Auteur}, {Annee}, Pages:{NombrePages}");
}
