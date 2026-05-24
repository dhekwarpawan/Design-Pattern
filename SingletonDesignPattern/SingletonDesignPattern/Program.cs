using SingletonDesignPattern;

Console.WriteLine("Application Started\n");

PaymentService paymentService =
    new PaymentService();


paymentService.ProcessPayment();

Console.WriteLine();



Console.WriteLine("\nApplication Finished");

Console.ReadLine();