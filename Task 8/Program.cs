int a = 0;
for (int i = 0; i < 10; i++)
{
    string input = Console.ReadLine();
    int number = int.Parse(input);
    if (number % 2 != 0)
        a += 1;
        }
        if (a == 0) 
            Console.WriteLine("YES");
        else
        {
            Console.WriteLine("NO");
        }