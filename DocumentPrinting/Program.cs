namespace DocumentPrinting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Herro Zawarudo!");

            // Create an instance of Invoice and print it
            IPrintable invoice = new Invoice();
            invoice.Print();
            Console.WriteLine("\n----- >w> Ignore meh, me just divider <w< -----\n");

            // Create an instance of Letter and print it
            IPrintable letter = new Letter();
            letter.Print();

            Console.WriteLine("\n----- >w> Ignore meh, me just divider <w< -----\n");
            // Create an instance of Report and print it
            IPrintable report = new Report();
            report.Print();
        }
    }
}
