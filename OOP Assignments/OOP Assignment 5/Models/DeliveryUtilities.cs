using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2.Models
{
    using System;

    namespace OOP_Assignment_2.Models
    {
        internal static class DeliveryUtilities
        {
            // Print Separator
            public static void PrintSeparator()
            {
                Console.WriteLine(new string('=', 50));
            }

            // Print System Time
            public static void PrintSystemTime()
            {
                Console.WriteLine($"System Time: {DateTime.Now}");
            }
        }
    }
}
