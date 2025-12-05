using System;
namespace BibliothequeProjet.Models;
public class DocumentPDF:Document{
    public double TailleEnMo{get;set;}
    public DocumentPDF(string t,string a,int y,double s):base(t,a,y){TailleEnMo=s;}
    public override void AfficherDetails()=>Console.WriteLine($"[PDF] {Titre} - {Auteur}, {Annee}, Taille:{TailleEnMo} Mo");
}
