using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalCertWinUI
{
    public class WeightUnits
    {
        public ObservableCollection<string> CbUnitContent { get; set; }

        public WeightUnits()
        {
            CbUnitContent = new ObservableCollection<string>
            {
                "lb",
                "oz",
                "kg",
                "g",
                "mg",
                "T"                
            };
        }


    }
}
