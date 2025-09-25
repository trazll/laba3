namespace laba3
{
    enum Light
    {
        Red,
        Yellow,
        Green
    }
    class Program
    {
        static void Main(string[] args)
        {
            Light currentLight = Light.Green;
            Console.WriteLine($"Текущее состояние светофора: {currentLight}");

            switch (currentLight)
            {
                case Light.Green:
                    Console.WriteLine("Следующее состояние светофора: Red");
                    break;
            }
        }
    }
}