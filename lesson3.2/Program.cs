//main program
var cat = new Cat { Name = "Whiskers" };
Console.WriteLine($"{cat.Name} says: {cat.Speak()}");
class Animal
{
    public string Name {get;set;}
    public virtual string Speak()=>"...";
    }
    class Cat:Animal
    {
        public override string Speak()=> "Meow";
    }
