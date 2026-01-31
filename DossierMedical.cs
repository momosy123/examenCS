using System;

public class DossierMedical
{
    private string diagnostic;
    private string traitement;
    public int IdDossier { get; set; } 

    public DossierMedical(int id, string diag, string trait)
    {
        this.IdDossier = id;
        this.diagnostic = diag;
        this.traitement = trait;
    }

    public void AfficherDossier()
    {
        Console.WriteLine($"[Dossier N°{IdDossier}]");
        Console.WriteLine($"Diagnostic : {diagnostic}");
        Console.WriteLine($"Traitement : {traitement}");
    }
}