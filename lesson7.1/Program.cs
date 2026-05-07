var numbers = new List<int> { 1, 2, 3, 4, 5 };
IEnumerable<int> query = numbers.Where(n => n > 2);
IQueryable<int> q = numbers.AsQueryable().Where(n => n > 2);
Console.WriteLine($"IEnumerable: {string.Join(", ", query)}");
Console.WriteLine($"IQueryable: {string.Join(", ", q)}");