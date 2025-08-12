using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace CalCertWinUI.Models
{
    public class ScaleTestEntry : INotifyPropertyChanged
    {
        private double? _testWeight;
        private double? _deviceReading;
        private double? _tolerance;
        private double? _error;
        private string _passFail;

        public double? TestWeight
        {
            get => _testWeight;
            set
            {
                if (_testWeight != value)
                {
                    _testWeight = value;
                    OnPropertyChanged(nameof(TestWeight));
                }
            }
        }

        public double? DeviceReading
        {
            get => _deviceReading;
            set
            {
                if (_deviceReading != value)
                {
                    _deviceReading = value;
                    OnPropertyChanged(nameof(DeviceReading));
                }
            }
        }

        public double? Tolerance
        {
            get => _tolerance;
            set
            {
                if (_tolerance != value)
                {
                    _tolerance = value;
                    OnPropertyChanged(nameof(Tolerance));
                }
            }
        }

        public double? Error
        {
            get => _error;
            set
            {
                if (_error != value)
                {
                    _error = value;
                    OnPropertyChanged(nameof(Tolerance));
                }
            }
        }

        public string PassFail
        {
            get => _passFail;
            set
            {
                if (_passFail != value)
                {
                    _passFail = value;
                    OnPropertyChanged(nameof(PassFail));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public void CalculateToleranceAndPassFail(string classType)
        {
            if (TestWeight.HasValue && DeviceReading.HasValue)
            {
                Error = Convert.ToDouble(TestWeight - DeviceReading);
                if (classType == "Class III")
                {
                    return;
                }

                PassFail = Convert.ToDouble(Math.Abs(Convert.ToDecimal(Error))) <= Tolerance ? "Pass" : "Fail"; // Example logic
            }
        }
    }
 
}
