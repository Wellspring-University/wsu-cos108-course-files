// WSU-COS 108 Application Design and Software Productivity Laboratory
// Week 1  |  Program.cs: check that .NET works, and meet input, output and a loop
// (c) 2026 Wellspring University, Faculty of Computing. For registered WSU-COS 108 students.
using System.Runtime.InteropServices;

Console.WriteLine($"Hello from .NET {Environment.Version} on {RuntimeInformation.OSDescription.Split(' ')[0]}.");
Console.Write("What is your name? ");
string name = (Console.ReadLine() ?? "").Trim();
if (name.Length == 0)
    name = "stranger";
Console.WriteLine($"Welcome to WSU-COS 108, {name}.");

Console.Write("How many tasks are on your list today? ");
if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
{
    Console.WriteLine("That is not a number of tasks. Goodbye.");
    return 1;
}
for (int i = 1; i <= count; i++)
{
    Console.Write($"  task {i}: ");
    string task = Console.ReadLine() ?? "";
    Console.WriteLine($"  -> noted: {task.Trim()}");
}
Console.WriteLine($"{count} task(s) noted. Goodbye, {name}.");
return 0;
