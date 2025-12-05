using System;
namespace BibliothequeProjet.Models;
public class Magazine:Document{
    public int Numero{get;set;}
    public Magazine(string t,string a,int y,int n):base(t,a,y){Numero=n;}
    public override void AfficherDetails()=>Console.WriteLine($"[Magazine] {Titre} - {Auteur}, {Annee}, Numéro:{Numero}");
}
