#!/usr/bin/env dotnet

// # Async/Await
// * Task    → asynchrone Operation ohne Rückgabewert (wie Promise<void>)
// * Task<T> → asynchrone Operation mit Rückgabewert T (wie Promise<T>)

Console.WriteLine("Starting the application...\n");
Console.WriteLine("Requesting user data...");

// * Fall 1L direkt auf der Ergebnise warten
// var user = await FetchUserDataAsync();
// Console.WriteLine($"Result: {user}");

// * Fall 2: Task starten, zwischendurch weiterarbeiten, erst später awaiten
// var backgroundTask = FetchUserDataAsync();
// DoSomethingElse();
// var user = await backgroundTask;
// Console.WriteLine($"{user}");

// * Fall 3: sequentiell (nacheinder - dauert 3x 2s = ~6s)
// string user1 = await FetchUserDataAsync();
// string user2 = await FetchUserDataAsync();
// string user3 = await FetchUserDataAsync();
// Console.WriteLine($"{user1}");
// Console.WriteLine($"{user2}");
// Console.WriteLine($"{user3}");

// * Fall4: parallel mit Task.WhenAll (dauert nur ~2s)
// var fetchAllUSer = await Task.WhenAll(
//     FetchUserDataAsync(),
//     FetchUserDataAsync(),
//     FetchUserDataAsync()
// );

// foreach (var r in fetchAllUSer)
// {
//     Console.WriteLine($"{r}");
// }

// * Fall 5: Task kombinieren - parallele Requests + Live Spinner
// var fetchingAllAgain = Task.WhenAll(
//     FetchUserDataAsync(),
//     FetchUserDataAsync(),
//     FetchUserDataAsync()
// );

// var spinner = Loader(fetchingAllAgain);

// await Task.WhenAll(fetchingAllAgain, spinner);

// * Fall6: Echter HTTP-Request mit HttpClient
string todos = await FetchDataAsync("https://jsonplaceholder.typicode.com/todos/1");
Console.WriteLine(todos);

static async Task<string> FetchUserDataAsync()
{
    Console.WriteLine($"Request started");

    await Task.Delay(6000);

    Console.WriteLine($"Data recieved");

    return "User Karl";
}

static void DoSomethingElse()
{
    Console.WriteLine($"\nDo stuff...");
    Console.WriteLine($"\nDo more stuff...");
}

static async Task Loader(Task t)
{
    string[] frames = [".", "-", "*", "-"];
    var i = 0;

    while (!t.IsCompleted)
    {
        // i = 0 → 0 % 4 = 0 (".")
        // i = 1 → 1 % 4 = 1 ("-")
        // i = 2 → 2 % 4 = 2 ("*")
        // i = 3 → 3 % 4 = 3 ("-")
        // i = 4 → 4 % 4 = 0 (".")  ← fängt wieder von vorne an!
        Console.Write($"{frames[i % frames.Length]}\r");
        i++;
        await Task.Delay(100);
    }
}

async Task<string> FetchDataAsync(string url)
{
    using var httpClient = new HttpClient();
    string data = await httpClient.GetStringAsync(url);
    return data;
}


// # JS/TS                       C#
// Promise<void>/Promise<T>      Task / Task<T>
// Promise.all([...])            Task.WhenAll(...)
// fetch + response.json()       httpClient.GetStringAsync(url) + JsonSerializer.Deserialize<T>
// try / catch um await          try / catch um await
