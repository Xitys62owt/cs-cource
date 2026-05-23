using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskHub;

public interface IAsyncFileStorage<T>
{
    Task SaveAsync(string path, IReadOnlyCollection<T> items, CancellationToken cancellationToken = default);

    Task<List<T>> LoadAsync(string path, CancellationToken cancellationToken = default);
}

public sealed class JsonFileStorage<T> : IAsyncFileStorage<T>
{
    private readonly JsonSerializerOptions _serializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task SaveAsync(
        string path,
        IReadOnlyCollection<T> items,
        CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = new FileStream(
            path,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            4096,
            useAsync: true);

        await JsonSerializer.SerializeAsync(stream, items, _serializerOptions, cancellationToken);
    }

    public async Task<List<T>> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Файл не найден.", path);
        }

        await using var stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            4096,
            useAsync: true);

        var items = await JsonSerializer.DeserializeAsync<List<T>>(stream, _serializerOptions, cancellationToken);
        return items ?? new List<T>();
    }
}
