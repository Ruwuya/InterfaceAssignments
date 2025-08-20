using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentPrinting
{
    public class Invoice : IPrintable
    {
        public void Print()
        {
            // Simulate printing an invoice with document details
            Console.WriteLine("Printing Invoice...");
            Console.WriteLine("Invoice Number: 12345");
            Console.WriteLine("Date: 2023-10-01");
            Console.WriteLine("Customer: John Doe");
            Console.WriteLine("Items:");
            Console.WriteLine("Bacon Ipsum");
            Console.WriteLine("Price: 100 kr");
            Console.WriteLine("Details: ");
            Console.WriteLine("Bacon ipsum dolor amet rump turducken t-bone salami turkey sirloin. \nShort loin tongue tail venison frankfurter chislic.");

        }
    }
}
