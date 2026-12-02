using GenericsExercise.Models;
using GenericsExercise.Services;
using GenericsExercise.Utils;

// # Aufgabe 1: GenericRepository<T>
// * Ein generisches Repository funktioniert mit verschiedenen Typen, solange sie "where T : class, IIdentifiable" erfüllen.
Console.WriteLine("== Mitarbeitende ==");
var employeeRepo = new GenericRepository<Employee>();
employeeRepo.Add(
    new Employee
    {
        Id = 1,
        Name = "Ada",
        Department = "R&D",
    }
);
employeeRepo.Add(
    new Employee
    {
        Id = 2,
        Name = "Grace",
        Department = "Ops",
    }
);

Employee? employeeOne = employeeRepo.GetById(1);
Console.WriteLine($"GetById(1): {employeeOne}");

Employee? missingEmployee = employeeRepo.GetById(99);
Console.WriteLine($"GetById(99) ist null: {missingEmployee is null}");

bool employeeUpdated = employeeRepo.Update(
    new Employee
    {
        Id = 2,
        Name = "Grace Hopper",
        Department = "Ops",
    }
);
Console.WriteLine($"Update Id 2: {employeeUpdated}");

bool employeeDeleted = employeeRepo.Delete(1);
Console.WriteLine($"Delete Id 1: {employeeDeleted}");

bool missingEmployeeDeleted = employeeRepo.Delete(99);
Console.WriteLine($"Delete Id 99: {missingEmployeeDeleted}");

// Ungültiger Fall: doppelte Id wirft InvalidOperationException
try
{
    employeeRepo.Add(
        new Employee
        {
            Id = 2,
            Name = "Doppelt",
            Department = "Ops",
        }
    );
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Fehler bei doppelter Id: {ex.Message}");
}

foreach (Employee employee in employeeRepo.GetAll())
{
    Console.WriteLine($"  {employee}");
}

Console.WriteLine();
Console.WriteLine("== Blog-Beiträge ==");
var postRepo = new GenericRepository<BlogPost>();
postRepo.Add(
    new BlogPost
    {
        Id = 1,
        Title = "Generics in C#",
        Likes = 10,
    }
);
postRepo.Add(
    new BlogPost
    {
        Id = 2,
        Title = "Delegates verstehen",
        Likes = 25,
    }
);

BlogPost? postOne = postRepo.GetById(1);
Console.WriteLine($"GetById(1): {postOne}");

bool postUpdated = postRepo.Update(
    new BlogPost
    {
        Id = 1,
        Title = "Generics in C# 14",
        Likes = 15,
    }
);
Console.WriteLine($"Update Id 1: {postUpdated}");

bool missingPostUpdated = postRepo.Update(
    new BlogPost
    {
        Id = 3,
        Title = "Fehlt",
        Likes = 0,
    }
);
Console.WriteLine($"Update Id 3: {missingPostUpdated}");

bool postDeleted = postRepo.Delete(2);
Console.WriteLine($"Delete Id 2: {postDeleted}");

foreach (BlogPost post in postRepo.GetAll())
{
    Console.WriteLine($"  {post}");
}

// Diese Fehler fängt der Compiler schon vor dem Start ab:
// var intRepo = new GenericRepository<int>();                                  // Fehler CS0452: int ist ein Value Type (where T : class)
// var personRepo = new GenericRepository<Person>();                            // Fehler CS0311: Person implementiert IIdentifiable nicht
// employeeRepo.Add(new BlogPost { Id = 10, Title = "Falsch", Likes = 0 });     // Fehler CS1503: employeeRepo akzeptiert nur Employee

// # Aufgabe 2: Pair<T1, T2> (class) vs. PairRecord<T1, T2> (record)
Console.WriteLine();
Console.WriteLine("== Pair<T1, T2> (class) ==");
var p1 = new Pair<int, string>(7, "seven");
var p2 = new Pair<int, string>(7, "seven");
Console.WriteLine($"p1: {p1}");

// ? Warum ergibt p1 == p2 hier False, obwohl beide (7, "seven") enthalten?
// Pair ist eine normale Klasse (Reference Type): == vergleicht standardmäßig die Speicheradresse,
// und p1 und p2 sind zwei getrennte Objekte im Heap (wie { a: 7 } === { a: 7 } in JavaScript).
Console.WriteLine($"p1 == p2: {p1 == p2}");
var (number, word) = p1;
Console.WriteLine($"Deconstructed: {number}, {word}");

Console.WriteLine("== PairRecord<T1, T2> (record) ==");
var r1 = new PairRecord<int, string>(7, "seven");
var r2 = new PairRecord<int, string>(7, "seven");
Console.WriteLine($"r1: {r1}");

// Ein record liefert kostenlos: Konstruktor, Properties, Wertgleichheit (==, !=, Equals, GetHashCode),
// lesbares ToString(), Deconstruct und with-Ausdrücke.
Console.WriteLine($"r1 == r2: {r1 == r2}");
var (rNumber, rWord) = r1;
Console.WriteLine($"Deconstructed: {rNumber}, {rWord}");

// # Aufgabe 3: Generische Methode Swap<T>
Console.WriteLine();
Console.WriteLine("== Swap<T> ==");
int a = 1;
int b = 2;

// ! ref muss auch beim Aufruf stehen – erst damit darf Swap die Variablen selbst vertauschen.
Swap(ref a, ref b);
Console.WriteLine($"a = {a}, b = {b}");

string x = "hello";
string y = "world";
Swap(ref x, ref y);
Console.WriteLine($"x = {x}, y = {y}");

// Swap(ref a, ref x); // Fehler CS0411: Der Compiler kann T nicht ableiten, weil int und string nicht derselbe Typ sind

// # Aufgabe 4: Generische Methode FindMax<T> mit Constraint
Console.WriteLine();
Console.WriteLine("== FindMax<T> ==");
int[] numbers = [5, 2, 9, 1, 3];
string[] words = ["apple", "pear", "banana"];
List<Person> people =
[
    new Person { Name = "Lin", Age = 29 },
    new Person { Name = "Mina", Age = 41 },
    new Person { Name = "Zed", Age = 35 },
];

Console.WriteLine($"int: {FindMax(numbers)}");

// Strings vergleicht CompareTo alphabetisch: "pear" steht hinter "apple" und "banana".
Console.WriteLine($"string: {FindMax(words)}");
Console.WriteLine($"Person: {FindMax(people)}");

// FindMax([new Employee { Id = 1, Name = "Ada", Department = "R&D" }]); // Fehler CS0311: Employee implementiert IComparable<Employee> nicht

// Lokale Funktionen für Aufgabe 3 und 4
static void Swap<T>(ref T first, ref T second)
{
    (first, second) = (second, first);
}

// * Ohne "where T : IComparable<T>" würde item.CompareTo(max) nicht kompilieren.
static T FindMax<T>(IEnumerable<T> items)
    where T : IComparable<T>
{
    T max = items.First();

    foreach (T item in items)
    {
        if (item.CompareTo(max) > 0)
        {
            max = item;
        }
    }

    return max;
}
