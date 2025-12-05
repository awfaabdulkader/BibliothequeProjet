using System;
namespace BibliothequeProjet.Models;
public abstract class Document{
    public Guid Id{get;set;}
    public string Titre{get;set;}
    public string Auteur{get;set;}
    public int Annee{get;set;}
    protected Document(string t,string a,int y){Id=Guid.NewGuid();Titre=t;Auteur=a;Annee=y;}
    public abstract void AfficherDetails();
}
