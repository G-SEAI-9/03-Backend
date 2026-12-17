# Blog API · SQLite-Starter für den Wechsel zu PostgreSQL

Stand nach Testing und Monitoring mit SQLite, Identity und JWT. Die API legt in Development beim ersten Start die Datenbank mit zwei Demo-Usern und drei Posts an.

Im Ordner mit `BlogApi.slnx` mit dem .NET 10 SDK starten. Der Schlüssel gilt nur für diese Terminalsitzung.

```bash
export Jwt__Key="$(openssl rand -hex 32)"
dotnet run --project BlogApi
```

- [Posts](http://localhost:5080/posts)
- [Scalar](http://localhost:5080/scalar)
- [OpenAPI](http://localhost:5080/openapi/v1.json)
