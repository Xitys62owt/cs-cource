public interface IEntity
{
    int Id { get; }
}

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> storage = new Dictionary<int, T>();

    public int Count
    {
        get { return storage.Count; }
    }

    public void Add(T item)
    {
        if (storage.ContainsKey(item.Id))
        {
            throw new InvalidOperationException("Элемент с таким Id уже существует.");
        }

        storage.Add(item.Id, item);
    }

    public bool Remove(int id)
    {
        return storage.Remove(id);
    }

    public T? GetById(int id)
    {
        if (storage.TryGetValue(id, out T? item))
        {
            return item;
        }

        return default;
    }

    public IReadOnlyList<T> GetAll()
    {
        List<T> result = new List<T>();

        foreach (T item in storage.Values)
        {
            result.Add(item);
        }

        return result;
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        List<T> result = new List<T>();

        foreach (T item in storage.Values)
        {
            if (predicate(item))
            {
                result.Add(item);
            }
        }

        return result;
    }
}

public class Product : IEntity
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"Product: Id = {Id}, Name = {Name}, Price = {Price}";
    }
}

public class User : IEntity
{
    public int Id { get; }
    public string Login { get; }
    public string Email { get; }

    public User(int id, string login, string email)
    {
        Id = id;
        Login = login;
        Email = email;
    }

    public override string ToString()
    {
        return $"User: Id = {Id}, Login = {Login}, Email = {Email}";
    }
}

public class Program
{
    public static void Main()
    {
        Repository<Product> products = new Repository<Product>();

        products.Add(new Product(1, "Laptop", 2000));
        products.Add(new Product(2, "Mouse", 100));
        products.Add(new Product(3, "Monitor", 1200));

        Console.WriteLine("Поиск продукта по Id:");
        Product? product = products.GetById(1);
        Console.WriteLine(product);

        Console.WriteLine();

        Console.WriteLine("Продукты дороже 1000:");
        IReadOnlyList<Product> expensiveProducts = products.Find(p => p.Price > 1000);

        foreach (Product p in expensiveProducts)
        {
            Console.WriteLine(p);
        }

        Console.WriteLine();

        Console.WriteLine("Попытка добавить продукт с повторяющимся Id:");

        try
        {
            products.Add(new Product(1, "Phone", 900));
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine(exception.Message);
        }

        Console.WriteLine();

        Console.WriteLine("Все продукты:");
        IReadOnlyList<Product> allProducts = products.GetAll();

        foreach (Product p in allProducts)
        {
            Console.WriteLine(p);
        }

        Console.WriteLine();

        Console.WriteLine("Удаление продукта с Id = 2:");
        bool removed = products.Remove(2);
        Console.WriteLine($"Удален: {removed}");

        Console.WriteLine();

        Console.WriteLine("Все продукты после удаления:");
        foreach (Product p in products.GetAll())
        {
            Console.WriteLine(p);
        }

        Console.WriteLine();

        Repository<User> users = new Repository<User>();

        users.Add(new User(1, "ivan", "ivan.ivanov@example.com"));
        users.Add(new User(2, "petr", "petr.petrov@example.com"));

        Console.WriteLine("Работа с пользователями:");
        User? user = users.GetById(2);
        Console.WriteLine(user);

        Console.WriteLine();

        Console.WriteLine($"Количество продуктов: {products.Count}");
        Console.WriteLine($"Количество пользователей: {users.Count}");
    }
}