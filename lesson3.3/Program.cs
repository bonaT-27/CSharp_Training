Animal[] animals ={new Cat{Name="Whiskers"}, new Dog{Name="Rover"}};
foreach(var a in animals){
    Console.WriteLine($"{a.Name} says: {a.Speak()}");
}

class Animal
{
    public required string Name;
    public virtual string Speak()=>"...";
    }
    class Cat:Animal
    {
        public override string Speak()=> "Meow";    
}
class Dog:Animal
{
    public override string Speak()=> "Woof";
}