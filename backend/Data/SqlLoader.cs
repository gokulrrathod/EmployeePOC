using System.Collections.Concurrent;
using System.Reflection;

namespace EmployeeApi.Data;

// Loads .sql files embedded as resources (Sql/*.sql) so query text lives
// outside the C# code. Values are still always bound as parameters -
// this only avoids inline SQL strings, not string-built queries.
public static class SqlLoader
{
    private static readonly ConcurrentDictionary<string, string> Cache = new();
    private static readonly Assembly Assembly = typeof(SqlLoader).Assembly;

    public static string Load(string fileName)
    {
        return Cache.GetOrAdd(fileName, name =>
        {
            var resourceName = $"{Assembly.GetName().Name}.Sql.{name}";
            using var stream = Assembly.GetManifestResourceStream(resourceName)
                ?? throw new FileNotFoundException($"Embedded SQL resource not found: {resourceName}");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        });
    }
}
