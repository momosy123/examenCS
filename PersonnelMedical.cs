using System;

public class PersonnelMedical : Personne
{
    public string Matricule { get; set; }

    public PersonnelMedical(string nom, int age, string matricule) : base(nom, age)
    {
        this.Matricule = matricule;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine($"Personnel Médical - Matricule : {Matricule}");
    }
}