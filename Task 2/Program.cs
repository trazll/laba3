    enum OrderStatus
    {
        New,
        Processing,
        Shipped,
        Delivered
    }
    class Program
    {
        static void Main(string[] args)
        {
            OrderStatus currentStatus = OrderStatus.New;
            Console.WriteLine($"Текущий статус заказа: {currentStatus}");

            switch (currentStatus)
            {
                case OrderStatus.New:
                case OrderStatus.Processing:
                    Console.WriteLine("Можно отменить заказ");
                    break;
                case OrderStatus.Shipped:
                case OrderStatus.Delivered:
                    Console.WriteLine("Нельзя отменить заказ");
                    break;
            }
        }
    }