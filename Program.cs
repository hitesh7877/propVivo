/*int attendance = 75;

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

