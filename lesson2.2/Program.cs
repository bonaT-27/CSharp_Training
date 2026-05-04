var names = new List<string> { "Alice", "Bob", "Charlie" };
names.Add("Diana");
names.Insert(1, "Eve");
names.Remove("Charlie");
Console.WriteLine($"Count: {names.Count}");
names.ForEach(n=> Console.WriteLine(n));
