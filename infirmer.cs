using System;

public class Infirmier : PersonnelMedical
{
    public string Service { get; set; }

    public Infirmier(string nom, int age, string matricule, string service) 
        : base(nom, age, matricule)
    {
        this.Service = service;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine("--- INFIRMIER ---");
        Console.WriteLine($"Nom : {Nom} ({Age} ans)");
        Console.WriteLine($"Matricule : {Matricule}");
        Console.WriteLine($"Service : {Service}");
        Console.WriteLine("----------------");
    }
}