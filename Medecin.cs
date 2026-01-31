using System;

public class Medecin : PersonnelMedical
{
    public string Specialite { get; set; }

    public Medecin(string nom, int age, string matricule, string specialite) 
        : base(nom, age, matricule)
    {
        this.Specialite = specialite;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine("--- MÉDECIN ---");
        Console.WriteLine($"Nom : {Nom} ({Age} ans)");
        Console.WriteLine($"Matricule : {Matricule}");
        Console.WriteLine($"Spécialité : {Specialite}");
        Console.WriteLine("----------------");
    }
}