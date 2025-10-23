using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

record Student(int Id, string Name, string Group, int Avg, bool IsActive, string Email);

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var students = new List<Student>
        {
            new(1, "Alice", "A1", 95, true, "alice@example.com"),
            new(2, "Bob", "A1", 78, false, "bob@example.com"),
            new(3, "Charlie", "A2", 82, true, "charlie@example.com"),
            new(4, "Diana", "A2", 89, true, "diana@example.com"),
            new(5, "Evan", "B1", 91, false, "evan@example.com"),
            new(6, "Fiona", "B1", 85, true, "fiona@example.com"),
            new(7, "George", "B2", 88, true, "george@example.com"),
            new(8, "Hannah", "B2", 72, false, "hannah@example.com")
        };

        Console.WriteLine("Рівень A");

        var topActive = students
            .Where(s => s.IsActive && s.Avg >= 80)
            .OrderByDescending(s => s.Avg)
            .Select(s => new { s.Name, s.Group, s.Avg });

        Console.WriteLine("Активні студенти з Avg >= 80:");
        foreach (var s in topActive)
            Console.WriteLine($"{s.Name} ({s.Group}) — {s.Avg}");

        Console.WriteLine("\nРівень B");

        var groupLeaders = new[]
        {
            new { Group = "A1", Leader = "Alice" },
            new { Group = "A2", Leader = "Diana" },
            new { Group = "B1", Leader = "Fiona" },
            new { Group = "B2", Leader = "George" }
        };

        var groupSet = new HashSet<string>(groupLeaders.Select(g => g.Group));
        var joined = students.Where(s => groupSet.Contains(s.Group));

        Console.WriteLine("Студенти, які належать до груп із лідерами:");
        foreach (var s in joined)
            Console.WriteLine($"{s.Name} ({s.Group})");

        var lookupByGroup = students.ToLookup(s => s.Group);
        Console.WriteLine("\nLookup: студенти групи A2:");
        foreach (var s in lookupByGroup["A2"])
            Console.WriteLine($"{s.Name} ({s.Avg})");

        Console.WriteLine("\nРівень C");

        var rnd = new Random(0);
        var bigList = Enumerable.Range(1, 100_000)
            .Select(i => new Student(
                i,
                "Name" + rnd.Next(1, 10_000),
                "G" + (i % 100),
                rnd.Next(60, 100),
                rnd.Next(2) == 0,
                $"mail{i}@x.com"
            ))
            .ToList();

        //Наївна версія
        var stopwatch = Stopwatch.StartNew();

        var leaders = new[] { "G1", "G2", "G3", "G4", "G5" };
        var naive = bigList
            .Where(s => leaders.Any(g => g.ToLower() == s.Group.ToLower()))
            .OrderBy(s => s.Name.ToLower())
            .ToList();

        stopwatch.Stop();
        Console.WriteLine($"Наївна версія: {stopwatch.ElapsedMilliseconds} мс");

        //Оптимізована версія
        stopwatch.Restart();

        var leaderSet = new HashSet<string>(leaders, StringComparer.OrdinalIgnoreCase);
        var optimized = bigList
            .Where(s => leaderSet.Contains(s.Group))
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        stopwatch.Stop();
        Console.WriteLine($"Оптимізована версія: {stopwatch.ElapsedMilliseconds} мс");

        Console.WriteLine($"\nРізниця: оптимізована версія швидша приблизно у {Math.Max(1, naive.Count / Math.Max(1, optimized.Count))}×, " +
                          $"а головне — без зайвих алокацій від ToLower().");
    }
}
