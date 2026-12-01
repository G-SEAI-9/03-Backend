#!/usr/bin/env dotnet

// # Generics
using System.Reflection.Metadata;

List<int> numbers = [1, 2, 3, 4];
List<string> words = ["Hello", "salut", "ciao"];

// Dictionary<int, string>

// ? Generics lassen sich beliebig verschachteln – dann stehen viele spitze Klammern hintereinander.
// Lesehilfe von außen nach innen:
// List< ... >                     → eine Liste ...
//   Dictionary<int, ... >         → deren Elemente Dictionaries mit int-Key sind ...
//     List<string>                → und deren Values wiederum Listen aus Strings sind
List<Dictionary<int, List<string>>> nested = [];

List<Customer> customers = [new Customer { Name = "Karl" }, new Customer { Name = "Hannah" }];

List<Product> products =
[
    new Product { ProductName = "Laptop" },
    new Product { ProductName = "Apple" },
];

Repository<Customer> customerRepo = new();
Repository<Product> productRepo = new();
Repository<Monster> monsterRepo = new();

// Repository<int> intRepo = new();
// Repository<string> stringRepo = new();
// stringRepo.Add("Hello");

customerRepo.Add(new Customer { Id = 1, Name = "John" });
foreach (var c in customerRepo.GetAll())
{
    Console.WriteLine($"{c.Id}: {c.Name}");
}

// customerRepo.Add(new Product { ProductName = "Laptop" });

// # Interfaces (ohne Generics)
interface ICustomerRepository
{
    IEnumerable<Customer> GetAll();
    Customer? GetById(int id);

    void Add(Customer entity);
    void Update(Customer entity);
    void Delete(Customer entity);
}

interface IProductRepository
{
    IEnumerable<Product> GetAll();
    Product? GetById(int id);

    void Add(Product entity);
    void Update(Product entity);
    void Delete(Product entity);
}

// # Generisches Interface & Klasse
interface IRepository<T>
{
    IEnumerable<T> GetAll();
    T? GetById(int id);

    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}

// CustomerRepository : IRepository<Customer>{ }

// union ShopItem(Customer, Product); // .NET 11

class Repository<T> : IRepository<T>
    where T : class, IEntity
{
    private readonly List<T> _entities = [];

    public void Add(T entity)
    {
        _entities.Add(entity);
    }

    public void Delete(T entity)
    {
        _entities.Remove(entity);
    }

    public IEnumerable<T> GetAll()
    {
        return _entities;
    }

    public T? GetById(int id)
    {
        return _entities.FirstOrDefault(e => e.Id == id);
    }

    public void Update(T entity)
    {
        throw new NotImplementedException();
    }
}

// # Models

interface IEntity
{
    int Id { get; set; }
}

class Customer : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

class Product : IEntity
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
}

class Monster : IEntity
{
    public int Id { get; set; }
    public string MonsterName { get; set; } = string.Empty;
}
