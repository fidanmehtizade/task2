int n = int.Parse(Console.ReadLine());
int mertebe = 1;
while (n > 0)
{
    Console.WriteLine(mertebe + "-ci mertebe: " + n % 10);
    n = n / 10;
    mertebe++;
}
