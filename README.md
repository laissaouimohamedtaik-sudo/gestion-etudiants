# Gestion des étudiants — Windows Forms
Projet pédagogique BTS DAI : application Windows en C# (.NET 8), MySQL/MariaDB et MySqlConnector. Version graphique de l'application console, avec la même base de données et les mêmes données.

## Lancer sous Windows
1. Démarrer MySQL dans XAMPP. Si nécessaire, démarrer Apache puis ouvrir http://localhost/phpmyadmin et importer `schema.sql`. Ne pas recréer une base déjà existante : ce script est non destructif.
2. Extraire le ZIP. Dans VS Code : File > Open Folder > gestion-etudiants-gui.
3. Terminal > New Terminal, exécuter `dotnet restore` puis `dotnet run`.
4. Pour une configuration MySQL différente, définir la variable d'environnement `STUDENTS_DB` (ne jamais publier un mot de passe). La configuration par défaut est locale, port 3306, utilisateur root sans mot de passe (XAMPP de développement uniquement).

## Fonctions
- Ajouter un étudiant, afficher la liste, rechercher par nom/email/filière.
- Cliquer sur une ligne pour modifier ou supprimer ; confirmation avant suppression.
- Nouveau : réinitialiser le formulaire. Actualiser : réafficher toutes les données.
- Validation des champs et requêtes SQL paramétrées.

## Fichiers
- Program.cs : démarrage de l'application.
- MainForm.cs : interface et événements des boutons.
- EtudiantRepository.cs : accès aux données (CRUD).
- GestionGraphique.csproj : dépendances et configuration.
- schema.sql : structure SQL compatible avec la version console.

## Test avant publication
Créer un étudiant fictif avec un email exemple, vérifier la liste, modifier la filière, rechercher le nom, puis supprimer. Fermer et relancer pour vérifier la persistance des données restantes. Ne pas publier de données personnelles réelles ni de secrets.

Projet modèle fourni avec assistance IA, à tester, comprendre et personnaliser avant présentation. Le code n'a pas été compilé ou exécuté sous Windows lors de sa préparation.
