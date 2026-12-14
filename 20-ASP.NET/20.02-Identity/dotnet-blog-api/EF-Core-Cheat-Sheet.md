# EF Core Cheat Sheet

## Wann nutze ich was?

| Ich will …                                       | Nutze                                                  |
| ------------------------------------------------ | ------------------------------------------------------ |
| nur lesen und zurückgeben                        | `AsNoTracking()` + `Select(...)` ins DTO               |
| laden, ändern, speichern                         | **ohne** `AsNoTracking`, dann `SaveChangesAsync()`     |
| einen Datensatz per ID                           | `FindAsync(id)`                                        |
| einen Datensatz per Bedingung oder mit `Include` | `FirstOrDefaultAsync(...)`                             |
| nur prüfen, ob es etwas gibt                     | `AnyAsync(...)`                                        |
| Daten der verknüpften Tabelle im DTO             | Navigation Property im `Select` (`p.User.Name`)        |
| verknüpftes Objekt am getrackten Entity          | `Include(p => p.User)`                                 |
| optional filtern                                 | `var query = ...;` + `if` + `query = query.Where(...)` |

## Was wird daraus in SQL?

| C# (EF Core)                            | SQL (SQLite)                                                     |
| --------------------------------------- | ---------------------------------------------------------------- |
| `ToListAsync()`                         | `SELECT …` – erst hier wird die Abfrage gesendet                 |
| `Where(...)`                            | `WHERE …`                                                        |
| `OrderBy` / `OrderByDescending`         | `ORDER BY … ASC` / `DESC`                                        |
| `Select(...)`                           | `SELECT` nur mit diesen Spalten                                  |
| `p.User.Name` im `Select`               | `INNER JOIN "Users"`, nur Spalte `Name`                          |
| `Include(p => p.User)`                  | `INNER JOIN "Users"`, **alle** Spalten                           |
| `FirstOrDefaultAsync(...)`              | `SELECT … WHERE … LIMIT 1`                                       |
| `FindAsync(id)`                         | erst Tracking prüfen, sonst `SELECT … WHERE "Id" = … LIMIT 1`    |
| `AnyAsync(...)`                         | `SELECT EXISTS (…)`                                              |
| `Contains(search)`                      | `instr(…) > 0` – unterscheidet Groß/klein                        |
| `EF.Functions.Like(..., $"%{search}%")` | `LIKE '%…%'` – ignoriert Groß/klein (ASCII)                      |
| `Add(...)` + `SaveChangesAsync()`       | `INSERT INTO …`                                                  |
| Property ändern + `SaveChangesAsync()`  | `UPDATE … SET` nur geänderte Spalten – nichts geändert, kein SQL |
| `Remove(...)` + `SaveChangesAsync()`    | `DELETE FROM …`                                                  |

## Merksätze

- `IQueryable` ist nur ein Bauplan. SQL läuft erst bei `ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync` …
- `UserId` ist die ID in der Datenbank, `User` ist das Objekt dazu in C#.
- Ohne `Include` oder `Select` bleibt `post.User` `null`.
- Entities nie direkt als JSON zurückgeben → Zyklus `Post → User → Posts`. Immer DTOs.
