# Présentation PowerPoint — Application de Réservation d'Hôtel (.NET 8)

## Slide 1 : Page de Titre
- **Titre :** Application de Gestion & Réservation d'Hôtel — *Grand Hotel Atlas*
- **Sous-titre :** Mini-Projet .NET (WPF Back-Office & ASP.NET Core MVC Front-Office)
- **Équipe :** Groupe de 4 étudiants

## Slide 2 : Sommaire
1. Problématique & Objectifs
2. Architecture & Choix Techniques
3. Conception UML
4. Démonstration Back-Office (WPF)
5. Démonstration Front-Office (ASP.NET Core MVC)
6. Fonctionnalités Avancées (PDF, QR Code, Excel/CSV, Logs, Emails)
7. Conclusion & Perspectives

## Slide 3 : Problématique & Objectifs
- Digitaliser la gestion hôtelière : éviter les doubles réservations et centraliser les données.
- Offrir un **Back-Office Desktop** ergonomique pour le personnel.
- Offrir un **Front-Office Web** accessible aux clients 24h/24.

## Slide 4 : Architecture Technique (.NET 8)
- **Couche Core :** Entités métier, Enums, Interfaces.
- **Couche Data :** EF Core + SQLite, Services (PDF, QR, Email, Excel/CSV, Logs).
- **Back-Office :** WPF (.NET 8 Windows) + Injection de dépendances.
- **Front-Office :** ASP.NET Core MVC + Cookie Authentication + Bootstrap 5.

## Slide 5 : Base de Données & Sécurité
- Modèle relationnel : `Employee`, `Client`, `RoomType`, `Room`, `Reservation`, `Payment`, `Alert`.
- Mots de passe hachés via **PBKDF2-SHA256** (100 000 itérations + sel aléatoire).
- Journalisation des événements dans des fichiers logs quotidiens (`Serilog`).

## Slide 6 : Back-Office Desktop (WPF)
- Tableau de bord avec KPIs en temps réel (Taux d'occupation, Revenus, Alertes).
- Gestion CRUD complète avec **Recherche, Filtrage, Tri et Pagination**.
- Export / Import Excel (`.xlsx`) et CSV.
- Génération de QR Code et édition de Bon de Réservation PDF.

## Slide 7 : Front-Office Web (ASP.NET Core MVC)
- Inscription et connexion sécurisée des clients.
- Catalogue des chambres avec filtres (dates, capacité, tri par prix).
- Réservation en ligne avec calcul automatique du séjour et envoi d'email asynchrone.
- Téléchargement du Bon de Réservation PDF avec QR Code.

## Slide 8 : Conclusion & Perspectives
- Solution complète, modulaire et prête pour la production.
- **Évolutions futures :** Paiement en ligne (Stripe/CMI), API REST mobile, tableau de bord analytique avancé.
