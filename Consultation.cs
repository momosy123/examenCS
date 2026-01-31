using System;

public class Consultation
{
    public Patient LePatient { get; set; }
    public Medecin LeMedecin { get; set; }
    public DossierMedical LeDossier { get; set; }
    public string DateConsultation { get; set; }

    public Consultation(Patient p, Medecin m, DossierMedical d, string date)
    {
        this.LePatient = p;
        this.LeMedecin = m;
        this.LeDossier = d;
        this.DateConsultation = date;
    }

    public void AfficherDetails()
    {
        Console.WriteLine("=================================");
        Console.WriteLine($"CONSULTATION DU : {DateConsultation}");
        Console.WriteLine("--- Patient ---");
        LePatient.AfficherInfos();
        Console.WriteLine("--- Médecin ---");
        LeMedecin.AfficherInfos();
        Console.WriteLine("--- Détails Médicaux ---");
        LeDossier.AfficherDossier(); 
        Console.WriteLine("=================================\n");
    }
}