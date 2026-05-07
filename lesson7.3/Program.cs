var people = new[]
{
    new{Name="Alice",City="London"},
    new{Name="Bob",City="Paris"},
    new{Name="Charlie",City="London"},
};
var groups = people.GroupBy(p => p.City);
foreach (var g in groups)
{
    Console.WriteLine($"{g.Key}: {string.Join(", ", g.Select(p => p.Name))}");
    Console.WriteLine("---");
}
var cities= new[]
{
    new {City = "London", Country = "UK"},
    new {City = "Paris", Country = "France"},
};
var joined = people.Join(cities, p => p.City, c => c.City, (p, c) => $"{p.Name} lives in {c.Country}");
foreach (var item in joined)
{
    Console.WriteLine(item);
}