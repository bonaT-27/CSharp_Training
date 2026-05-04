
Vehicle bike = new Bicycle();
bike.Start();
Console.WriteLine($"Bike has {bike.Wheels} wheels");
abstract class Vehicle
{
   public abstract int Wheels {get;}
   public void Start()=> Console.WriteLine($"Engine started");

}
class Bicycle: Vehicle
{
    public override int Wheels => 2;
}