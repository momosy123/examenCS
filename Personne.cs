using System;

public abstract class Personne
{
    public string Nom { get; set; }
    public int Age { get; set; }

    public Personne(string nom, int age)
    {
        this.Nom = nom;
        this.Age = age;
    }

    public abstract void AfficherInfos();
}