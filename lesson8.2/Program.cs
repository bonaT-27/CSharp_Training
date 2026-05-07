Func <int ,int , int > operation = (a, b) => a + b ;
Action<string> greet=name=>Console.WriteLine($"Hello, {name}!");
Predicate<int> isEven= n => n % 2 == 0;

System.Console.WriteLine(operation(5, 7));
greet("World");
System.Console.WriteLine(isEven(4)); // True
System.Console.WriteLine(isEven(5)); // False