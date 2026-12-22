# Grand Hotel Atlas — Application de Réservation d'Hôtel (.NET 10)

Application complète de gestion et de réservation d'hôtel composée de :
- **Back-Office (Desktop WPF)** : Administration complète (employés, clients, types de chambres, disponibilité, réservations, paiements, alertes, tableaux de bord, export/import Excel & CSV, QR Code, PDF, emails asynchrones).
- **Front-Office (Web ASP.NET Core MVC)** : Espace client (création de compte, connexion, recherche/filtrage/tri/pagination des chambres, réservation en ligne avec confirmation par email asynchrone, téléchargement du bon de réservation PDF avec QR Code).

## Architecture de la Solution
- `src/HotelReservation.Core` : Entités métier, énumérations, pagination, interfaces de services.
- `src/HotelReservation.Data` : `HotelDbContext` (Entity Framework Core + SQLite), `DbSeeder`, services (`AuthService`, `QrCodeService`, `PdfService`, `EmailService`, `ExcelCsvService`, `AlertService`, `LoggingHelper`).
- `src/HotelReservation.BackOffice` : Application Desktop WPF (.NET 10 Windows).
- `src/HotelReservation.FrontOffice` : Application Web ASP.NET Core MVC (.NET 10).
- `docs/` : Rapport complet et contenu de présentation PPT.

## Prérequis
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (ou Visual Studio 2022/2026 avec charge de travail Desktop .NET et ASP.NET).

## Lancement rapide
```bash
# Restaurer et compiler toute la solution
dotnet restore
dotnet build

# Lancer le Front-Office Web (ASP.NET Core MVC)
dotnet run --project src/HotelReservation.FrontOffice

# Lancer le Back-Office Desktop (WPF - Windows)
dotnet run --project src/HotelReservation.BackOffice
```

## Comptes de démonstration (générés automatiquement)
- **Back-Office (Admin)** : `admin` / `Admin@123`
- **Front-Office (Client)** : `karim.tazi@email.com` / `Client@123`

## Configuration Email (SMTP)
Dans `src/HotelReservation.FrontOffice/appsettings.json` (et `App.xaml.cs` pour le Back-office), renseignez `EmailSettings` et passez `Enabled` à `true` pour activer l'envoi réel via MailKit. Par défaut, les emails sont journalisés dans `logs/`.
