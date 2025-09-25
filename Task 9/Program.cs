int count = 0;
int i = 0;
Console.WriteLine("Добро пожаловать на стрельбище!");
Console.WriteLine("Введите 'Стоп', чтобы завершить стрельбу.");
while (true)
{
    Console.Write("Нажмите Enter для выстрела: ");
    string input = Console.ReadLine();
    if (input == "Стоп")
    {
        break;
    }
    if (string.IsNullOrEmpty(input))
    {
        Console.WriteLine("Выстрел совершен");
        count++;
    }
    i++;
    }
    Console.WriteLine($"Израсходованно боеприпасов: {count}");      
