# DotForum

[![CI](https://github.com/kenirt/DotForum/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/kenirt/DotForum/actions/workflows/ci.yml)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)](https://learn.microsoft.com/aspnet/core/mvc/overview)
[![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![Code Style: CSharpier](https://img.shields.io/badge/code%20style-CSharpier-00A8E8)](https://csharpier.com/)

[English](../README.md) | **Polski**

Internetowe forum dyskusyjne stworzone w technologii **ASP.NET Core MVC** na platformie **.NET 10**.

## Struktura projektu

```text
DotForum.slnx
├── DotForum.Domain          # Encje i reguły domenowe
├── DotForum.Application     # Przypadki użycia (Use Cases) oraz interfejsy repozytoriów (Scrutor DI)
├── DotForum.Infrastructure  # Dostęp do danych (EF Core) i implementacje infrastruktury
└── DotForum.Web             # Kontrolery ASP.NET Core MVC, ViewModele oraz widoki Razor
```

## Uruchomienie projektu

### Wymagania

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Uruchomienie lokalne

```bash
# Pobranie paczek NuGet oraz lokalnych narzędzi .NET (CSharpier)
dotnet restore
dotnet tool restore

# Kompilacja i uruchomienie aplikacji
dotnet run --project DotForum.Web
```

## Praca z repozytorium

### Formatowanie kodu (CSharpier)

Formatowanie jest automatycznie weryfikowane przez GitHub Actions przy każdym PR. Zalecane jest zainstalowanie wtyczki **CSharpier** w IDE (Rider / Visual Studio / VS Code) z włączoną opcją *Format on Save*, lub uruchamianie z terminala:

```bash
# Sformatowanie wszystkich plików C# oraz .csproj
dotnet csharpier format .

# Sprawdzenie formatowania bez modyfikacji plików
dotnet csharpier check .
```

### Konfiguracja Git Blame

Aby lokalny `git blame` / GitLens w IDE pomijał początkowy commit formatujący (interfejs GitHub robi to automatycznie):

```bash
git config blame.ignoreRevsFile .git-blame-ignore-revs
```

### Konwencja branchy i commitów

Stosujemy [Conventional Commits](https://www.conventionalcommits.org/) oraz spójne prefiksy gałęzi:

- **Branche:** `feat/...`, `fix/...`, `style/...`, `chore/...`, `ci/...`, `docs/...`
- **Commity:** `feat: add thread creation form`, `style: format codebase`, `ci: add dotnet build check`
