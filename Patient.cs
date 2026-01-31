using System;

public class Patient : Personne
{
    public int NumeroDossier { get; set; }

    public Patient(string nom, int age, int numeroDossier) : base(nom, age)
    {
        this.NumeroDossier = numeroDossier;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine("--- PATIENT ---");
        Console.WriteLine($"Nom : {Nom}");
        Console.WriteLine($"Âge : {Age} ans");
        Console.WriteLine($"Dossier N° : {NumeroDossier}");
        Console.WriteLine("----------------");
    }
}