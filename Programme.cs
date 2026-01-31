using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Personne> listePersonnes = new List<Personne>(); 
        List<DossierMedical> listeDossiers = new List<DossierMedical>();
        List<Consultation> listeConsultations = new List<Consultation>();

        bool continuer = true;

        while (continuer)
        {
            Console.WriteLine("\n=== GESTION CENTRE DE SANTÉ ===");
            Console.WriteLine("1. Ajouter un patient");
            Console.WriteLine("2. Ajouter un médecin ou infirmier");
            Console.WriteLine("3. Créer un dossier médical");
            Console.WriteLine("4. Créer une consultation");
            Console.WriteLine("5. Afficher toutes les personnes");
            Console.WriteLine("6. Afficher les consultations");
            Console.WriteLine("7. Quitter");
            Console.Write("Votre choix : ");
            
            string choix = Console.ReadLine();

            switch (choix)
            {
                case "1": 
                    Console.WriteLine("\n--- Nouveau Patient ---");
                    Console.Write("Nom : ");
                    string nomP = Console.ReadLine();
                    Console.Write("Age : ");
                    int ageP = int.Parse(Console.ReadLine()); 
                    Console.Write("Numéro de dossier (entier) : ");
                    int numD = int.Parse(Console.ReadLine());

                    Patient p = new Patient(nomP, ageP, numD);
                    listePersonnes.Add(p);
                    Console.WriteLine("Patient ajouté !");
                    break;

                case "2": 
                    Console.WriteLine("\n--- Nouveau Personnel ---");
                    Console.WriteLine("a. Médecin");
                    Console.WriteLine("b. Infirmier");
                    string type = Console.ReadLine();

                    Console.Write("Nom : ");
                    string nomM = Console.ReadLine();
                    Console.Write("Age : ");
                    int ageM = int.Parse(Console.ReadLine());
                    Console.Write("Matricule : ");
                    string mat = Console.ReadLine();

                    if (type == "a")
                    {
                        Console.Write("Spécialité : ");
                        string spe = Console.ReadLine();
                        Medecin doc = new Medecin(nomM, ageM, mat, spe);
                        listePersonnes.Add(doc);
                    }
                    else
                    {
                        Console.Write("Service : ");
                        string serv = Console.ReadLine();
                        Infirmier inf = new Infirmier(nomM, ageM, mat, serv);
                        listePersonnes.Add(inf);
                    }
                    Console.WriteLine("Personnel ajouté !");
                    break;

                case "3": 
                    Console.WriteLine("\n--- Nouveau Dossier Médical ---");
                    Console.Write("ID du dossier (pour le retrouver) : ");
                    int idDos = int.Parse(Console.ReadLine());
                    Console.Write("Diagnostic : ");
                    string diag = Console.ReadLine();
                    Console.Write("Traitement : ");
                    string trait = Console.ReadLine();

                    DossierMedical dm = new DossierMedical(idDos, diag, trait);
                    listeDossiers.Add(dm);
                    Console.WriteLine("Dossier créé !");
                    break;

                case "4": 
                    Console.WriteLine("\n--- Nouvelle Consultation ---");
                    
                    if (listePersonnes.Count == 0 || listeDossiers.Count == 0)
                    {
                        Console.WriteLine("Erreur : Il faut d'abord créer des personnes et des dossiers.");
                        break;
                    }

                    Console.WriteLine("Choisissez un Patient (par son index 0, 1, 2...) :");
                    for (int i = 0; i < listePersonnes.Count; i++)
                    {
                        if (listePersonnes[i] is Patient)
                        {
                             Console.WriteLine($"{i}. {listePersonnes[i].Nom}");
                        }
                    }
                    int indexP = int.Parse(Console.ReadLine());
                    Patient lePatient = (Patient)listePersonnes[indexP];

                    Console.WriteLine("Choisissez un Médecin (par son index) :");
                    for (int i = 0; i < listePersonnes.Count; i++)
                    {
                        if (listePersonnes[i] is Medecin)
                        {
                             Console.WriteLine($"{i}. {listePersonnes[i].Nom}");
                        }
                    }
                    int indexM = int.Parse(Console.ReadLine());
                    Medecin leMedecin = (Medecin)listePersonnes[indexM];

                    Console.WriteLine("Choisissez un Dossier (par son index) :");
                    for (int i = 0; i < listeDossiers.Count; i++)
                    {
                        Console.WriteLine($"{i}. Dossier ID {listeDossiers[i].IdDossier}");
                    }
                    int indexD = int.Parse(Console.ReadLine());
                    DossierMedical leDossier = listeDossiers[indexD];

                    Console.Write("Date de consultation : ");
                    string date = Console.ReadLine();

                    Consultation c = new Consultation(lePatient, leMedecin, leDossier, date);
                    listeConsultations.Add(c);
                    Console.WriteLine("Consultation enregistrée !");
                    break;

                case "5": 
                    Console.WriteLine("\n--- LISTE DU PERSONNEL ET PATIENTS ---");
                    foreach (Personne pTemp in listePersonnes)
                    {
                        pTemp.AfficherInfos(); 
                    }
                    break;

                case "6": 
                    Console.WriteLine("\n--- HISTORIQUE CONSULTATIONS ---");
                    foreach (Consultation cTemp in listeConsultations)
                    {
                        cTemp.AfficherDetails();
                    }
                    break;

                case "7":
                    continuer = false;
                    Console.WriteLine("Au revoir !");
                    break;

                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }
        }
    }
}