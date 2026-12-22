# DotForum

[![CI](https://github.com/kenirt/DotForum/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/kenirt/DotForum/actions/workflows/ci.yml)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)](https://learn.microsoft.com/aspnet/core/mvc/overview)
[![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![Code Style: CSharpier](https://img.shields.io/badge/code%20style-CSharpier-00A8E8)](https://csharpier.com/)

**English** | [Polski](docs/README.pl.md)

Discussion forum web application built with **ASP.NET Core MVC** on **.NET 10**.

## Project Structure

```text
DotForum.slnx
├── DotForum.Domain          # Core domain entities, rules, and repository interfaces
├── DotForum.Application     # Use cases and service abstractions (Scrutor DI)
├── DotForum.Infrastructure  # Data access (EF Core) and infrastructure implementations
└── DotForum.Web             # ASP.NET Core MVC controllers, view models, and Razor views
```

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run Locally

```bash
# Restore NuGet packages and local .NET tools (CSharpier)
dotnet restore
dotnet tool restore

# Build and start the web application
dotnet run --project DotForum.Web
```

## Development Workflow

### Code Formatting (CSharpier)

Formatting is enforced in CI on every push and pull request. Install the **CSharpier** extension in your IDE (Rider / Visual Studio / VS Code) with *Format on Save* enabled, or run it manually:

```bash
# Format all C# and project files
dotnet csharpier format .

# Verify formatting without modifying files
dotnet csharpier check .
```

### Git Blame Configuration

To ignore bulk formatting commits in local `git blame` / IDE GitLens (GitHub's web UI does this automatically):

```bash
git config blame.ignoreRevsFile .git-blame-ignore-revs
```

### Branch & Commit Conventions

We follow [Conventional Commits](https://www.conventionalcommits.org/) and matching branch prefixes:

- **Branches:** `feat/...`, `fix/...`, `style/...`, `chore/...`, `ci/...`, `docs/...`
- **Commits:** `feat: add thread creation form`, `style: format codebase`, `ci: add dotnet build check`
