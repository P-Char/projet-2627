# Académie des Héros (HeroAcademy)

Application de bureau développée en **C#** avec **Windows Forms (.NET)** dans le cadre d'un cours à la **Haute École Libre de Bruxelles (HELB)**.

L'application permet de gérer une académie de héros.
<!-- À COMPLÉTER : une ou deux phrases sur ce que fait exactement l'application (ex. gérer les héros, leurs classes, leurs missions...) -->

---

## Aperçu

<!-- À COMPLÉTER : ajoute une ou deux captures d'écran -->
<!-- ![Fenêtre principale](docs/screenshots/main.png) -->

---

## Fonctionnalités

<!-- À COMPLÉTER : adapte la liste à ce que fait vraiment ton application -->

- Affichage de la liste des héros
- Ajout d'un nouveau héros via un formulaire
- Modification et suppression d'un héros
- Validation des données saisies avant l'enregistrement

---

## Technologies

| Technologie | Utilisation |
|---|---|
| C# | Langage principal |
| .NET | Plateforme |
| Windows Forms | Interface graphique |
| Visual Studio | Environnement de développement |
<!-- À COMPLÉTER : version de .NET, base de données ou fichier de sauvegarde si utilisé -->

---

## Installation

### Prérequis

- Windows
- Visual Studio 2022 (ou plus récent) avec la charge de travail **Développement .NET Desktop**
- SDK .NET <!-- À COMPLÉTER : version, ex. .NET 8 -->

### Lancer le projet

1. Cloner le dépôt :

   ```bash
   git clone https://github.com/<ton-utilisateur>/projet-2627.git
   ```

2. Ouvrir le fichier `projet-2627.sln` dans Visual Studio.
3. Lancer l'application avec **F5** (ou le bouton **Démarrer**).

### En ligne de commande

```bash
cd projet-2627
dotnet build
dotnet run --project projet-2627
```

---

## Structure du projet

<!-- À COMPLÉTER : adapte avec les vrais noms de tes classes et formulaires -->

```
projet-2627/
  projet-2627.sln
  projet-2627/
    Program.cs           Point d'entrée de l'application
    HeroAcademy.BusinessLogic/      
    HeroAcademy.DataAccess/
    HeroAcademy.Models/              Classes métier (Hero, ...)
    HeroAcademy.Presentation/        Fenêtres (formulaire principal, formulaires d'ajout...)     
    HeroAcademy.Tests/               
```

---

## Auteur

**Charles Pereira Cortes**
Étudiant en informatique, Haute École Libre de Bruxelles (HELB)

---

## Licence

Projet réalisé dans un cadre scolaire, Haute École Libre de Bruxelles (HELB).
