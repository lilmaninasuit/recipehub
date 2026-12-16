# RecipeHub

ASP.NET Core MVC aplikace pro sdílení receptů a plánování jídelníčků.

## Požadavky

- .NET 10 SDK
- SQL Server LocalDB (pro lokální vývoj ve Windows)
- Visual Studio, JetBrains Rider nebo .NET CLI

## Struktura

- `src\RecipeHub.Domain` – doménové entity, enumy a porty pro repozitáře a Identity operace.
- `src\RecipeHub.Application` – aplikační služby, jejich kontrakty a interní aplikační modely.
- `src\RecipeHub.Infrastructure` – EF Core, `RecipeHubDbContext`, Identity a implementace doménových portů.
- `src\RecipeHub.Web` – ASP.NET Core MVC, controllery, pohledy a konfigurace Dependency Injection.

Application a Infrastructure závisí na Domain, nikoli navzájem. Web používá aplikační kontrakty a v composition rootu registruje jejich infrastrukturní implementace.

## Sestavení a spuštění

Příkazy spusťte z kořenové složky repozitáře:

```powershell
dotnet tool restore
dotnet build RecipeHub.sln
dotnet ef database update --project src\RecipeHub.Infrastructure --startup-project src\RecipeHub.Web
dotnet run --project src\RecipeHub.Web
```

Lokální manifest nástroje `dotnet-ef` je v kořeni jako `dotnet-tools.json`. Aplikace při startu rovněž automaticky aplikuje čekající migrace a vloží počáteční role a číselníky.

Connection string `DefaultConnection` je nastaven v `src\RecipeHub.Web\appsettings.json`. Pro jiné prostředí upravte místní konfiguraci; do repozitáře nevkládejte hesla ani jiné tajné údaje. Nový výchozí administrátorský účet se vytvoří pouze tehdy, když je nastaveno `Seed:AdminPassword` v User Secrets nebo proměnné prostředí `Seed__AdminPassword`.

## Funkce

- Registrace a přihlášení přes ASP.NET Core Identity s rolemi `Admin` a `User`.
- Prohlížení a vyhledávání receptů podle textu (včetně názvů ingrediencí), kategorie, obtížnosti a stravovacích preferencí.
- Vytváření, úprava a mazání vlastních receptů; správu všech receptů má také administrátor.
- Komentáře k receptům a soukromé jídelníčky uživatelů.
- Administrace kategorií, ingrediencí, stravovacích preferencí, komentářů, jídelníčků a uživatelských údajů.
- Serverová validace včetně vlastního atributu `[MinWords]`; klientská validace je doplňková.

Administrace uživatelů zobrazuje a upravuje pouze e-mail, zobrazované jméno a role. Hash hesla není součástí administrátorského rozhraní.

## Databáze

Projekt používá Code First a migrace Entity Framework Core v `src\RecipeHub.Infrastructure\Data\Migrations`. Datový model zahrnuje recepty, kategorie, ingredience, stravovací preference, komentáře, jídelníčky a jejich vazební entity.

## Ověření

Solution lze sestavit příkazem `dotnet build RecipeHub.sln`. Samostatný testovací projekt v solution aktuálně není. Běh aplikace vyžaduje funkční databázi a místní konfiguraci connection stringu.
