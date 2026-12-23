
class Mage : Character
{
    public Mage(string name) : base (name) { }
    public void CastFireball() =>
        Console.WriteLine($"{Name} casts Fireball !");

    public override void Attack() =>
        Console.WriteLine($"{Name} swings sword !");
}