public static class CollectionUtils
{
    public static List<T> Distinct<T>(List<T> source)
    {
        List<T> result = new List<T>();
        HashSet<T> seen = new HashSet<T>();

        foreach (T item in source)
        {
            if (seen.Add(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        Dictionary<TKey, List<TValue>> result = new Dictionary<TKey, List<TValue>>();

        foreach (TValue item in source)
        {
            TKey key = keySelector(item);

            if (!result.TryGetValue(key, out List<TValue>? group))
            {
                group = new List<TValue>();
                result[key] = group;
            }

            group.Add(item);
        }

        return result;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        Dictionary<TKey, TValue> result = new Dictionary<TKey, TValue>();

        foreach (KeyValuePair<TKey, TValue> pair in first)
        {
            result[pair.Key] = pair.Value;
        }

        foreach (KeyValuePair<TKey, TValue> pair in second)
        {
            if (result.TryGetValue(pair.Key, out TValue oldValue))
            {
                result[pair.Key] = conflictResolver(oldValue, pair.Value);
            }
            else
            {
                result[pair.Key] = pair.Value;
            }
        }

        return result;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source.Count == 0)
        {
            throw new InvalidOperationException("Коллекция пуста");
        }

        T maxItem = source[0];
        TKey maxKey = selector(maxItem);

        for (int i = 1; i < source.Count; i++)
        {
            TKey currentKey = selector(source[i]);

            if (currentKey.CompareTo(maxKey) > 0)
            {
                maxItem = source[i];
                maxKey = currentKey;
            }
        }

        return maxItem;
    }
}


public class Product
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"Product: Name = {Name}, Price = {Price}";
    }
}

public class Program
{
    public static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 2, 3, 1 };
        Console.WriteLine("Distinct на List<int>:");
        PrintList(CollectionUtils.Distinct(numbers));
        Console.WriteLine();

        List<string> names = new List<string> { "Ivan", "Petr", "Ivan", "Anna" };
        Console.WriteLine("Distinct на List<string>:");
        PrintList(CollectionUtils.Distinct(names));
        Console.WriteLine();

        List<string> words = new List<string> { "cat", "dog", "apple", "table", "sun" };
        Dictionary<int, List<string>> groupedWords =
            CollectionUtils.GroupBy(words, word => word.Length);

        Console.WriteLine("GroupBy:");
        foreach (KeyValuePair<int, List<string>> pair in groupedWords)
        {
            Console.Write(pair.Key + ": ");
            PrintList(pair.Value);
        }
        Console.WriteLine();

        Dictionary<string, int> first = new Dictionary<string, int>
        {
            { "apple", 2 },
            { "banana", 1 }
        };

        Dictionary<string, int> second = new Dictionary<string, int>
        {
            { "apple", 3 },
            { "orange", 5 }
        };

        Dictionary<string, int> merged =
            CollectionUtils.Merge(first, second, (a, b) => a + b);

        Console.WriteLine("Merge:");
        foreach (KeyValuePair<string, int> pair in merged)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
        Console.WriteLine();

        List<Product> products = new List<Product>
        {
            new Product("Laptop", 2000),
            new Product("Mouse", 100),
            new Product("Monitor", 1200)
        };

        Product maxProduct = CollectionUtils.MaxBy(products, product => product.Price);

        Console.WriteLine("MaxBy:");
        Console.WriteLine(maxProduct);
    }

    private static void PrintList<T>(List<T> list)
    {
        foreach (T item in list)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
}