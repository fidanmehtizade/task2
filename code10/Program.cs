int x = int.Parse(Console.ReadLine());
int y = int.Parse(Console.ReadLine());
int z = int.Parse(Console.ReadLine());
int result = Math.Min(x, Math.Min(y, z));
Console.WriteLine(result);
