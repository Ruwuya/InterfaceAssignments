namespace PaymentSystemWithInterface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Herro Zawarudo!");

            // Create an instance of CreditCardPayment
            IPayment payment = new CreditCardPayment();
            // Processing a payment of 1000kr.
            payment.ProcessPayment(1000m);

            Console.WriteLine("\n----- >w> Ignore meh, me just divider <w< -----\n");

            // Create an instance of a PayPalPayment
            payment = new PayPalPayment();
            // Processing a payment of 500kr.
            payment.ProcessPayment(500m);


            // extra assignment:
            // Create a list of IPayment then call ProcessPayment on each payment type
            Console.WriteLine("\n----- >w> Extra assignment <w< -----\n");
            // Create a list of payments
            List<IPayment> payments = new List<IPayment>
            {
                new CreditCardPayment(),
                new PayPalPayment(),
            };
            foreach (var p in payments)
            {
                p.ProcessPayment(200m);
            }
        }
    }
}
