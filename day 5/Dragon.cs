

class Dragon : Character, Iflyable
{
    public Dragon(string name) : base(name) { }
    public override void Attack() =>
        Console.WriteLine($"{Name} breathes fire !");
    public void Fly () =>
        Console.WriteLine($"{Name} takes flight!");
}