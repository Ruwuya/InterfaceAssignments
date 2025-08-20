using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DocumentPrinting
{
    public class Report : IPrintable
    {
        public void Print()
        {
            // Simulate printing a report with document details
            Console.WriteLine("Printing Report...");
            Console.WriteLine("Report Title: Monthly Sales Report");
            Console.WriteLine("Date: 2023-10-01");
            Console.WriteLine("Author: Jane Smith");
            Console.WriteLine("Summary:");
            Console.WriteLine("Burgdoggen tri-tip porchetta bacon chislic short loin capicola biltong turducken bresaola pork loin pig cupim buffalo tenderloin.");
        }
    }
}
