var ages = new Dictionary<string, int>
{
    {"Alice", 30},
    {"Bob", 25},
    {"Charlie", 35}
};
ages["Diana"] = 28;
if (ages.TryGetValue("Alice", out int aliceAge))
{
    Console.WriteLine($"Alice's age: {aliceAge}");
}
foreach (var kvp in ages)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}