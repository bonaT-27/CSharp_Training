var p1 = new Point { X=10, Y=20 };
var p2=p1;
p2.X=99;
Console.WriteLine($"p1: {p1.X} "); 

var bob = new Person { Name="Bob" };
var alice = bob;
alice.Name="Alice";
Console.WriteLine($"bob: {bob.Name} ");
struct Point { public int X; public int Y; }
//reference type
class Person { public string Name; }