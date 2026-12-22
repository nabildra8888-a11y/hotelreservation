# Rapport de Mini-Projet .NET : Application de Réservation d'Hôtel

**Projet :** Grand Hotel Atlas — Système de Gestion et de Réservation Hôtelière  
**Technologies :** .NET 8, WPF, ASP.NET Core MVC, Entity Framework Core, SQLite, QuestPDF, QRCoder, ClosedXML, MailKit, Serilog  

---

## 1. Cahier des Charges

### 1.1 Contexte et Objectif
L'objectif est de concevoir et développer une application complète permettant de gérer les réservations d'un établissement hôtelier à travers deux interfaces complémentaires partageant la même base de données et la même couche métier :
1. **Un Back-Office Desktop (WPF)** destiné aux administrateurs, managers et réceptionnistes.
2. **Un Front-Office Web (ASP.NET Core MVC)** destiné aux clients souhaitant consulter les chambres et réserver en ligne.

### 1.2 Besoins Fonctionnels
**Back-Office (WPF) :**
- Authentification sécurisée des employés (hachage PBKDF2-SHA256).
- Tableau de bord (taux d'occupation, chambres disponibles, revenus encaissés, réservations actives, alertes).
- Gestion CRUD des employés/utilisateurs, clients, types de chambres (tarifs, capacité, images, équipements), chambres (statut/disponibilité), réservations et paiements.
- Recherche, filtrage, tri et pagination sur toutes les listes.
- Exportation & importation de données au format Excel (`.xlsx`) et CSV (`.csv`).
- Génération de QR Code unique par réservation et édition de bon de réservation PDF.
- Envoi asynchrone de notifications par email.
- Centre d'alertes automatiques (arrivées du jour, départs du jour, chambres en maintenance).

**Front-Office (ASP.NET Core MVC) :**
- Création de compte client et authentification par cookie.
- Recherche, filtrage par capacité, tri par prix/nom et pagination des types de chambres.
- Réservation en ligne avec vérification automatique de disponibilité sans chevauchement de dates.
- Envoi asynchrone de l'email de confirmation.
- Espace « Mes Réservations » avec téléchargement du bon PDF incluant le QR Code et possibilité d'annulation.

### 1.3 Besoins Techniques
- Architecture en couches (`Core`, `Data`, `BackOffice`, `FrontOffice`).
- ORM Entity Framework Core avec base de données SQLite (partagée entre Desktop et Web).
- Journalisation dans des fichiers logs quotidiens (`Serilog.Sinks.File`).
- Gestion de version sous Git / GitHub.

---

## 2. Conception (UML & Architecture)

### 2.1 Architecture Logicielle
```mermaid
flowchart TB
    WPF["HotelReservation.BackOffice (WPF Desktop)"] --> DATA["HotelReservation.Data (EF Core & Services)"]
    MVC["HotelReservation.FrontOffice (ASP.NET Core MVC)"] --> DATA
    DATA --> CORE["HotelReservation.Core (Entités, Enums, Interfaces)"]
    DATA --> DB[("SQLite Database")]
    DATA --> LOGS["Fichiers Logs (Serilog)"]
```

### 2.2 Diagramme de Classes (Entités Principales)
```mermaid
classDiagram
    class Employee {
        +int Id
        +string FullName
        +string Username
        +string Email
        +UserRole Role
        +bool IsActive
    }
    class Client {
        +int Id
        +string FullName
        +string Email
        +string Phone
        +string IdentityNumber
    }
    class RoomType {
        +int Id
        +string Name
        +decimal BasePricePerNight
        +int Capacity
        +string ImagePath
    }
    class Room {
        +int Id
        +string RoomNumber
        +int Floor
        +RoomStatus Status
    }
    class Reservation {
        +int Id
        +string ReservationCode
        +DateTime CheckInDate
        +DateTime CheckOutDate
        +decimal TotalPrice
        +ReservationStatus Status
        +string QrCodePayload
    }
    class Payment {
        +int Id
        +decimal Amount
        +PaymentMethod Method
        +PaymentStatus Status
    }
    class Alert {
        +int Id
        +string Title
        +string Message
        +AlertType Type
        +bool IsRead
    }
    RoomType "1" --> "*" Room
    Client "1" --> "*" Reservation
    Room "1" --> "*" Reservation
    Reservation "1" --> "*" Payment
```

---

## 3. Mise en Œuvre

### 3.1 Base de Données et Accès aux Données
La classe `HotelDbContext` configure les relations et contraintes d'unicité (`Username`, `Email`, `RoomNumber`, `ReservationCode`). Au démarrage, `DbSeeder.SeedAsync` initialise automatiquement les comptes de démonstration, les types de chambres, les chambres et une réservation exemple.

### 3.2 Services Transversaux
- **QrCodeService (`QRCoder`)** : Encode les informations clés de la réservation dans un QR Code PNG.
- **PdfService (`QuestPDF`)** : Génère un bon de réservation A4 professionnel intégrant le QR Code.
- **ExcelCsvService (`ClosedXML`)** : Exporte et importe les clients et réservations en `.xlsx` et `.csv`.
- **EmailService (`MailKit`)** : Envoie les confirmations de manière asynchrone (`async/await`) avec journalisation Serilog.
- **QueryExtensions** : Extension générique `ToPagedResultAsync` assurant la pagination uniforme côté serveur.
