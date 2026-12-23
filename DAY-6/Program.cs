<<<<<<< HEAD
﻿
=======
﻿/*int attendance = 75;

if (attendance >= 75)
{
    Console.WriteLine("Eligible for Exam");
}
else
{
    Console.WriteLine("Attendance Shortage");
}
*/
/*for (int i=1; i<=3; i++ )
{
    Console.WriteLine($"Attempt(i)");

}
var battery = 10;
while( battery>0)
{
    Console.WriteLine($"Your battery percentage is{battery}");
    battery--;
}
*/
/*
string [] collection = ["quantum compilers" ,"stark stack" , " binary marvels" , "vibranium core"];
foreach (var item in collection)
{
    Console.WriteLine(item);
}
*/
using System.Data;

Console.Write("Enter Your Name ");
String ? name = Console.ReadLine();

Console.Write("Enter your birth year:  ");
int.TryParse(Console.ReadLine(), out int birthyear);

//string operation
Console.WriteLine($"hi {name}, you are roughly{2026-birthyear}years old ");





using System;

// Base class
class Character
{
    public virtual void Attack()
    {
        Console.WriteLine("Character attacks.");
    }
}

// Derived class
class Warrior : Character
{
    public override void Attack()
    {
        Console.WriteLine("Warrior attacks with a sword.");
    }
}

// Interface
interface IFlyable
{
    void Fly();
}

// Derived class implementing an interface
class Mage : Character, IFlyable
{
    public override void Attack()
    {
        Console.WriteLine("Mage attacks with a fire spell.");
    }

    public void Fly()
    {
        Console.WriteLine("Mage is flying.");
    }
}

class Program
{
    static void Main()
    {
        Warrior warrior = new Warrior();
        Mage mage = new Mage();

        warrior.Attack();
        mage.Attack();
        mage.Fly();
    }
}
>>>>>>> 6fa1ae45607f1d2027b1f2c50036ecd4679c9bfa
