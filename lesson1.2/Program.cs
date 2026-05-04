var pt1 = new Point { X = 10, Y = 20 };
var pt2 = new Point { X = 10, Y = 20 };
Console.WriteLine($"pt1 equals pt2? {pt1.Equals(pt2)}");

var emp1 = new Employee("Alice", 1);  
var emp2 = new Employee("Alice", 1);  
Console.WriteLine($"emp1 == emp2? {emp1 == emp2}");

var bob = new Person { Name = "Bob" };
var alice = bob;
alice.Name = "Alice";
Console.WriteLine($"bob: {bob.Name} ");
// struct
struct Point { 
    public int X; 
    public int Y; 
}

// class
class Person { 
    public string? Name;  
   
}

// record 
record Employee(string Name, int Id);