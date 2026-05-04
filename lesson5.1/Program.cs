var player = new Player(new Sword());
player.Fight();
// See https://aka.ms/new-console-template for more information --- IGNORE ---

interface Iweapon
{
    void Attack();
}
class Sword : Iweapon
{
    public void Attack()=> Console.WriteLine($"Swinging the sword");
}
class Player
{
    private Iweapon weapon;
    public Player(Iweapon weapon) => this.weapon = weapon;
    public void Fight()=> weapon.Attack();
}