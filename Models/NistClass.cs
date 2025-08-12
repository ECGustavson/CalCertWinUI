using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalCertWinUI
{
    public class NistClass
    {
        public ObservableCollection<string> CbClassContent { get; set; }

        public NistClass()
        {
            CbClassContent = new ObservableCollection<string>
            {
                "Class I",
                "Class II",
                "Class III",
                "Unmarked"
            };
        }
    }
}
