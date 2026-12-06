int x = int.Parse(Console.ReadLine());
int y = int.Parse(Console.ReadLine());
int result = -1;
for (int i = x; i >= 1; i--)
{
    if (i % y == 0)
    {
        result = i;
        break;
    }
}
Console.WriteLine(result);
