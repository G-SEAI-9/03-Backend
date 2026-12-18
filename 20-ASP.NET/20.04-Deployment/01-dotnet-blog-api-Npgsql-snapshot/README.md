# Blog API · SQLite-Starter für den Wechsel zu PostgreSQL

Stand nach Testing und Monitoring mit SQLite, Identity und JWT. Die API legt in Development beim ersten Start die Datenbank mit zwei Demo-Usern und drei Posts an.

Im Ordner mit `BlogApi.slnx` mit dem .NET 10 SDK starten. Die API verwendet den vorhandenen `Jwt:Key` aus den User Secrets der Testing-Lecture. Eine gesetzte Umgebungsvariable `Jwt__Key` hat Vorrang.

```bash
dotnet run --project BlogApi
```

Nur falls `Jwt:Key` fehlt, einmalig `dotnet user-secrets set "Jwt:Key" "$(openssl rand -hex 32)" --project BlogApi >/dev/null` ausführen.

- [Posts](http://localhost:5080/posts)
- [Scalar](http://localhost:5080/scalar)
- [OpenAPI](http://localhost:5080/openapi/v1.json)
