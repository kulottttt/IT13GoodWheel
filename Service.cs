using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Globalization; 

namespace GoodWheel
{
    internal class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; } // ✅ Add this property

        // Update this method to display the name AND price
        public override string ToString()
        {
            // This will format the text as: "Oil Change - ₱1,500.00"
            return $"{Name} - {Price.ToString("C", CultureInfo.GetCultureInfo("en-PH"))}";
        }
    }
}

