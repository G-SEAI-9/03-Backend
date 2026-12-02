using System.Diagnostics;

// # Aufgabe 2: Sequentiell vs. parallel (Task.WhenAll)
// * Wo das await steht, entscheidet den Ablauf: jeden Aufruf sofort awaiten = nacheinander; erst beide starten, dann await Task.WhenAll = gleichzeitig.
Console.WriteLine("== Sequential downloads ==");
var stopwatch = Stopwatch.StartNew();
await SimulateDownloadAsync("fileA.txt", 1000);
await SimulateDownloadAsync("fileB.txt", 1200);
Console.WriteLine($"Sequential elapsed: {stopwatch.ElapsedMilliseconds} ms");

Console.WriteLine();
Console.WriteLine("== Parallel downloads (Task.WhenAll) ==");
stopwatch.Restart();

// Beide Methodenaufrufe starten sofort ohne await und liefern laufende Tasks (wie Promises in JS).
Task<string> taskC = SimulateDownloadAsync("fileC.txt", 1000);
Task<string> taskD = SimulateDownloadAsync("fileD.txt", 1200);

// Erst await Task.WhenAll(...) wartet gemeinsam auf beide und sammelt die Ergebnisse in einem string[].
string[] results = await Task.WhenAll(taskC, taskD);
Console.WriteLine($"Parallel elapsed: {stopwatch.ElapsedMilliseconds} ms");
Console.WriteLine($"Results: {string.Join(", ", results)}");

// ? Warum ist der parallele Lauf rund eine Sekunde schneller als der sequentielle?
// Sequentiell startet fileB.txt erst, nachdem fileA.txt fertig ist (1000 + 1200 = ca. 2200 ms).
// Parallel laufen beide Task.Delay-Wartezeiten gleichzeitig, sodass insgesamt nur der längere Download zählt (ca. 1200 ms).

// string wrong = SimulateDownloadAsync("fileA.txt", 100); // Fehler CS0029: Ohne await liefert die Methode Task<string>, nicht string

// # Aufgabe 3: Error Handling mit try/catch
Console.WriteLine();
Console.WriteLine("== Error handling ==");
try
{
    string content = await SimulateDownloadAsync("fail_me.txt", 500);
    Console.WriteLine(content);
}
catch (InvalidOperationException ex)
{
    // * Eine Exception aus einer async-Methode landet im Task und wird genau beim await geworfen.
    Console.WriteLine($"Caught error: {ex.Message}");
}

// # Aufgabe 1 (+ Fehlerfall aus Aufgabe 3): Simulierte Download-Methode
static async Task<string> SimulateDownloadAsync(string fileName, int ms)
{
    Console.WriteLine($"Starting {fileName}");

    // StringComparison.OrdinalIgnoreCase erkennt auch "FAIL_ME.txt" – ohne diesen Parameter unterscheidet Contains Groß- und Kleinschreibung.
    if (fileName.Contains("fail", StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException($"Download failed for '{fileName}'.");
    }

    await Task.Delay(ms);
    Console.WriteLine($"Finished {fileName}");
    return $"Content of {fileName}";
}
