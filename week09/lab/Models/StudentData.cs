using System.Text.Json;

public static class StudentData
{
    private static readonly Lazy<IReadOnlyList<Student>> _students = new(Load);

    public static IReadOnlyList<Student> All => _students.Value;

    private static IReadOnlyList<Student> Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "students.json");
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<Student>>(json) ?? [];
    }
}
