using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentPrinting
{
    public class Letter : IPrintable
    {
        public void Print()
        {
            // Simulate printing a letter with document details
            Console.WriteLine("Printing Letter...");
            Console.WriteLine("Recipient: John Doe");
            Console.WriteLine("Date: 2023-10-01");
            Console.WriteLine("Ground round kielbasa spare ribs, jerky pork belly venison cupim beef ribs.\nFrankfurter beef flank salami, andouille bacon cow porchetta pork belly.");
        }
    }
}
