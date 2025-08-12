using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalCertWinUI
{
    public static class ClassificationHelper
    {
        public static double ConvertResolutionMetric(string unit, double resolution)
        {
            switch (unit)
            {
                case "mg":
                    return resolution / 1000;
                case "kg":
                    return resolution * 1000;
                default:
                    return resolution;
            }
        }
        public static double ConvertResolutionUS(string unit, double resolution)
        {
            switch (unit)
            {
                case "oz":
                    return resolution / 16;
                case "T":
                    return resolution * 2000;
                default:
                    return resolution;
            }
        }
        public static bool IsClass1(int counts, double resolution, string unit)
        {
            return counts >= 50000 && resolution <= 0.001 && (unit == "g" || unit == "mg" || unit == "kg");
        }

        public static bool IsClass2(int counts, double resolution, string unit)
        {
            return ((counts >= 100 && counts <= 100000 && resolution <= 0.05 && resolution >= 0.001) && (unit == "g" || unit == "mg" || unit == "kg")) ||
                   ((counts >= 5000 && counts <= 100000 && resolution >= 0.1) && (unit == "g" || unit == "mg" || unit == "kg"));
        }

        public static bool IsClass3(int counts, double resolution, string unit)
        {
            return ((counts >= 100 && counts <= 10000 && resolution <= 2.0 && resolution >= 0.1) && (unit == "g" || unit == "mg" || unit == "kg")) ||
                   ((counts >= 500 && counts <= 10000 && resolution >= 5) && (unit == "g" || unit == "mg" || unit == "kg")) ||
                   (counts >= 100 && counts <= 10000 && resolution >= 0.0002 && resolution <= 0.005 && unit == "lb") ||
                   (counts >= 100 && counts <= 10000 && resolution >= 0.0003125 && resolution <= 0.0078125 && unit == "oz") ||
                   (counts >= 500 && counts <= 10000 && resolution >= 0.01 && unit == "lb") ||
                   (counts >= 500 && counts <= 10000 && resolution >= 0.015625 && unit == "oz");
        }

        public static bool IsClass3L(int counts, double resolution, string unit)
        {
            return (counts >= 2000 && counts <= 10000 && resolution >= 2000.0 && unit == "lb") ||
                   (counts >= 2000 && counts <= 100000 && resolution >= 5.0 && unit == "lb");
        }

        public static string DetermineClassID(bool isClass1, bool isClass2, bool isClass3, bool isClass3L)
        {
            if (isClass3L) return "Class IIIL";
            if (isClass3) return "Class III";
            if (isClass2) return "Class II";
            if (isClass1) return "Class I";
            return "Unmarked";
        }
    }
}
