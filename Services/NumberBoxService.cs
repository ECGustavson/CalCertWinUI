using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Globalization.NumberFormatting;

namespace CalCertWinUI.Services
{
    public class NumberBoxService
    {
        public void SetNumberBoxFormat(int fractionDigits, params NumberBox[] numberBoxes)
        {
            var formatter = new DecimalFormatter
            {
                FractionDigits = fractionDigits
            };

            foreach (var numberBox in numberBoxes)
            {
                numberBox.NumberFormatter = formatter;
            }
        }
    }
}
