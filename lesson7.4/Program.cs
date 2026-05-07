var numbers= new List<int> { 1, 2, 3, 4, 5 };
var query = numbers.Where(n =>{
    Console.WriteLine($"Evaluating {n}");
    return n%2 == 0;
    });

Console.WriteLine("Query defined, but not executed yet.");
//trigger execution
var result=query.ToList();
Console.WriteLine("Query executed.");
System.Console.WriteLine($"Hello, World! {string.Join(", ", result)}");