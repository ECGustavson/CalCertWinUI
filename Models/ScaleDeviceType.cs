using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalCertWinUI
{
    public class ScaleDeviceType
    {
        public ObservableCollection<string> CbDeviceContent { get; set; }

        public ScaleDeviceType()
        {
            CbDeviceContent = new ObservableCollection<string>
            {
                "Floor Scale",
                "Bench Scale",
                "Tank",
                "Hopper",
                "Balance",  
                "Livestock"
            };
        }
    
    }
}
