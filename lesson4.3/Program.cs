var car = new Car();
car.Start();
car.Stop();

  interface IStoppable {
    void Stop();
}
 abstract class Vehicle
{ public abstract int Wheels {get;}
  public void Start()=> Console.WriteLine($" Started");

}
class Car: Vehicle, IStoppable
{
    public override int Wheels => 4;
    public void Stop()=> Console.WriteLine($" Car stopped");
}