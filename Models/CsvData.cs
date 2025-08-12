using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalCertWinUI
{
    public class CsvData
    {
        public required string Column1 { get; set; } // This is the client name
        public string? Column2 { get; set; } // Address Line 1
        public string? Column3 { get; set; } // Address Line 2
        // Add more properties as needed
    }
}
