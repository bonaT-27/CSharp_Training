// List<T> example
var ints = new List<int>{1,2,3};
ints.Add(4);
// Dictionary<TKey, TValue> example
var dict =new Dictionary<string ,int>
{
    { "one", 1 },
    { "two", 2 }
};          

// Access elements
Console.WriteLine($"Last int: {numbers[^1]}");          // Index from end
Console.WriteLine($"Value for 'one': {map["one"]}");
