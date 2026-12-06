int a = int.Parse(Console.ReadLine());
int b = int.Parse(Console.ReadLine());
int c = int.Parse(Console.ReadLine());
int cheapest = Math.Min(a, Math.Min(b, c));
Console.WriteLine( a + b + c - cheapest);
