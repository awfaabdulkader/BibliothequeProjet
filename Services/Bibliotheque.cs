using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using BibliothequeProjet.Models;
using BibliothequeProjet.Exceptions;

namespace BibliothequeProjet.Services;
public class Bibliotheque{
    private List<Document> docs=new();
    public void AjouterDocument(Document d)=>docs.Add(d);
    public void SupprimerDocument(Guid id){
        var d=docs.FirstOrDefault(x=>x.Id==id);
        if(d==null) throw new DocumentNonTrouveException("Document introuvable");
        docs.Remove(d);
    }
    public List<Document> Rechercher(string k){
        var r=docs.Where(d=>d.Titre.Contains(k,StringComparison.OrdinalIgnoreCase)
        || d.Auteur.Contains(k,StringComparison.OrdinalIgnoreCase)).ToList();
        if(!r.Any()) throw new DocumentNonTrouveException("Aucun document trouvé");
        return r;
    }
    public void AfficherTous(){foreach(var d in docs) d.AfficherDetails();}
    public void Sauvegarder(string f){
        using var fs=new FileStream(f,FileMode.Create);
        using var w=new StreamWriter(fs,Encoding.UTF8);
        foreach(var d in docs){
            if(d is Livre l) w.WriteLine($"Livre;{l.Id};{l.Titre};{l.Auteur};{l.Annee};{l.NombrePages}");
            else if(d is Magazine m) w.WriteLine($"Magazine;{m.Id};{m.Titre};{m.Auteur};{m.Annee};{m.Numero}");
            else if(d is DocumentPDF p) w.WriteLine($"PDF;{p.Id};{p.Titre};{p.Auteur};{p.Annee};{p.TailleEnMo}");
        }
    }
    public void Charger(string f){
        if(!File.Exists(f)) throw new FileNotFoundException();
        docs.Clear();
        using var fs=new FileStream(f,FileMode.Open);
        using var r=new StreamReader(fs);
        string? line;
        while((line=r.ReadLine())!=null){
            var p=line.Split(';');
            if(p.Length<6) throw new FormatException();
            switch(p[0]){
                case "Livre": docs.Add(new Livre(p[2],p[3],int.Parse(p[4]),int.Parse(p[5])){Id=Guid.Parse(p[1])}); break;
                case "Magazine": docs.Add(new Magazine(p[2],p[3],int.Parse(p[4]),int.Parse(p[5])){Id=Guid.Parse(p[1])}); break;
                case "PDF": docs.Add(new DocumentPDF(p[2],p[3],int.Parse(p[4]),double.Parse(p[5])){Id=Guid.Parse(p[1])}); break;
                default: throw new FormatException();
            }
        }
    }
}
