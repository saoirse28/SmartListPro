# SmartList Pro

**Your Offline, Intelligent Grocery Companion**

An intuitive, offline-first Android application built with .NET MAUI and Clean Architecture, designed to streamline your grocery planning and shopping experience.

## Features

- **Offline-First** — All data stored locally via SQLite, no internet required
- **Rich Item Details** — Quantity, price, expiry date, remarks, and categories
- **Live Budget Tracking** — Real-time running total updates as you add items
- **Fingerprint Lock** — Biometric authentication to protect your data (Android)
- **Share Lists** — Share shopping lists with family and friends
- **Clean Material Design** — Modern, responsive UI following Material Design 3 principles

## Architecture

This project follows **Clean Architecture** with strict layer separation:

```
SmartListPro/
├── src/
│   ├── SmartListPro.Domain/          # Entities, Enums, Value Objects, Interfaces
│   ├── SmartListPro.Application/     # ViewModels, Services, DTOs, Use Cases
│   ├── SmartListPro.Infrastructure/  # SQLite, Repositories, Platform Services
│   └── SmartListPro.Maui/            # MAUI App (UI, Pages, Controls, Converters)
└── tests/
    └── SmartListPro.Tests/           # Unit Tests
```

### Layer Dependencies (Inner → Outer)

- **Domain** → No dependencies (pure business logic)
- **Application** → Domain only
- **Infrastructure** → Domain + Application
- **Maui (Presentation)** → All layers

## Tech Stack

| Component | Technology |
|---|---|
| Framework | .NET 8 / MAUI |
| MVVM | CommunityToolkit.Mvvm |
| Database | SQLite (sqlite-net-pcl) |
| DI | Microsoft.Extensions.DependencyInjection |
| Biometrics | AndroidX Biometric |
| Community | CommunityToolkit.Maui |

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 17.8+ with MAUI workload
- Android SDK (API 33+)

### Build & Run

```bash
# Restore dependencies
dotnet restore SmartListPro.sln

# Build
dotnet build src/SmartListPro.Maui/SmartListPro.Maui.csproj -f net8.0-android

# Run on emulator/device
dotnet build src/SmartListPro.Maui/SmartListPro.Maui.csproj -f net8.0-android -t:Run
```

### Run Tests

```bash
dotnet test tests/SmartListPro.Tests/SmartListPro.Tests.csproj
```

## Pages

| Page | Description |
|---|---|
| **MainPage** | List of all shopping lists, create new, swipe to delete/share |
| **ShoppingListDetailPage** | Items in a list with running total, swipe to delete, mark purchased |
| **AddItemPage** | Form to add/edit item (name, qty, price, expiry, remarks, category) |
| **ProfilePage** | Fingerprint lock toggle, app info |

## License

This project is provided as-is for educational and development purposes.
