var name ="World";
var numbers= new [] { 1, 2, 3, 4, 5 };
List<int> list =numbers.ToList();

//explicitly typed variable
object obj = "Hello";
var str = (string)obj;
Console.WriteLine($"{name} .{string.Join(", ", numbers)}");