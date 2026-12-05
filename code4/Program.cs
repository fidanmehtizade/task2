int n = int.Parse(Console.ReadLine());
while (n % 2 ==0 && n > 0)
{
    n = n / 2;
}
if (n == 1)
    Console. WriteLine("Quvvetidir");
else
    Console.WriteLine("Quvveti deyil");
