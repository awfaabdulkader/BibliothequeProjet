using System;
namespace BibliothequeProjet.Exceptions;
public class DocumentNonTrouveException:Exception{
    public DocumentNonTrouveException(string msg):base(msg){}
}
