int m = int.Parse(Console.ReadLine());
int count = 0;
for (int i = 1; i <= m; i++)
{ if (i % 3 == 0)
        count++;
}
Console.WriteLine(count);
