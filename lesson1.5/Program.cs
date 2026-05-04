int[] primes = { 3, 2, 5, 7, 11 };
Array.Sort(primes);
//output unsorted

//sorted array
Console.WriteLine($"Sorted primes: {string.Join(", ", primes)}");
//Tuple
var person = (Name:"Alice",Age:30);
Console.WriteLine($"{person.Name} is {person.Age} years old.");