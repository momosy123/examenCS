# Gestion Centre de Santé - Application Console

Ce projet est une application en C# (Console Application) simulant la gestion administrative d'un centre de santé. Elle met en pratique les principes de la Programmation Orientée Objet (POO) tels que l'héritage, le polymorphisme et l'encapsulation.

## Structure du Projet

Le projet est composé des fichiers suivants :

* **Programme.cs** : Contient le point d'entrée (Main) et la boucle du menu principal.
* **Personne.cs** : Classe abstraite de base définissant les attributs communs (Nom, Age).
* **PersonnelMedical.cs** : Classe de base pour le personnel soignant, incluant un matricule.
* **Medecin.cs** : Classe dérivée représentant un médecin avec une spécialité.
* **infirmer.cs** : Classe dérivée représentant un infirmier avec un service d'affectation.
* **Patient.cs** : Classe représentant un patient avec un numéro de dossier administratif.
* **DossierMedical.cs** : Classe contenant les informations médicales (diagnostic et traitement).
* **Consultation.cs** : Classe associant un patient, un médecin et un dossier médical à une date donnée.

## Prérequis

* SDK .NET (version 6.0 ou supérieure recommandée).
* Un éditeur de code (Visual Studio, VS Code) ou un terminal.

## Compilation et Exécution

Vous pouvez compiler et exécuter le projet de deux manières.

### Méthode 1 : Via l'interface de ligne de commande .NET (Recommandé)

Placez-vous dans le dossier contenant les fichiers sources et lancez la commande suivante :

```bash
dotnet run