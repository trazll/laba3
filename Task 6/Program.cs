Console.WriteLine("Введите натуральное число n:");
string a = Console.ReadLine();
int n = int.Parse(a);
int i = 0;
while (i <= n)
{
    Console.WriteLine($"квадрат числа {i} равен {i * i}");
    i++;
}