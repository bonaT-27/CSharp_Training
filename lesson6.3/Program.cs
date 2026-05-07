var list =CreateInistance<List<int>>();
Console.WriteLine(list.GetType().Name);
PrintName(new Person());

T CreateInstance<T> () where T :new();
{
    return new T ();

}
void PrintName<T> (T entity) where T : IHasName
{
    Console.WriteLine(entity.Name);
}
interface IHasName{string Name {get;}}
class Person : IHasName
{
    public string Name=>"Alice";
}
//dom