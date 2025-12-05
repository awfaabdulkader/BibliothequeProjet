using System;
using BibliothequeProjet.Models;
using BibliothequeProjet.Services;
using BibliothequeProjet.Exceptions;

class Program{
    static void Main(){
        var b=new Bibliotheque();
        while(true){
            Console.WriteLine("\n1 Ajouter\n2 Afficher\n3 Rechercher\n4 Supprimer\n5 Save\n6 Load\n7 Quit");
            var c=Console.ReadLine();
            try{
                switch(c){
                    case "1":
                        Console.Write("Type: "); var t=Console.ReadLine()?.ToLower();
                        Console.Write("Titre: "); var ti=Console.ReadLine();
                        Console.Write("Auteur: "); var a=Console.ReadLine();
                        Console.Write("Année: "); var y=int.Parse(Console.ReadLine()!);
                        Document d = t switch{
                            "livre"=>new Livre(ti,a,y,int.Parse(Console.ReadLine()!)),
                            "magazine"=>new Magazine(ti,a,y,int.Parse(Console.ReadLine()!)),
                            "pdf"=>new DocumentPDF(ti,a,y,double.Parse(Console.ReadLine()!)),
                            _=>null
                        };
                        if(d!=null) b.AjouterDocument(d);
                        break;
                    case "2": b.AfficherTous(); break;
                    case "3":
                        Console.Write("Mot clé: ");
                        foreach(var doc in b.Rechercher(Console.ReadLine()!)) doc.AfficherDetails();
                        break;
                    case "4":
                        Console.Write("ID: "); b.SupprimerDocument(Guid.Parse(Console.ReadLine()!));
                        break;
                    case "5":
                        Console.Write("Chemin: "); b.Sauvegarder(Console.ReadLine()!); break;
                    case "6":
                        Console.Write("Chemin: "); b.Charger(Console.ReadLine()!); break;
                    case "7": return;
                }
            }catch(Exception ex){Console.WriteLine(ex.Message);}
        }
    }
}
