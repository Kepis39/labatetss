using System;
using System.Collections.Generic;
using System.Text;

namespace labatetss.ConsoleApp1
{
    public class GeometricProgression
    {
        public double First { get; set; }
        public int Count { get; set; }
        public double Ratio { get; set; }

        public GeometricProgression(double first, int count, double ratio)
        {
            First = first;
            Count = count;
            Ratio = ratio;
        }

        public double Sum()
        {
            if (Count <= 0) return 0;
            if (Math.Abs(Ratio - 1.0) < 1e-12) return First * Count;
            return First * (Math.Pow(Ratio, Count) - 1.0) / (Ratio - 1.0);
        }

        public double[] ToArray()
        {
            if (Count <= 0) return Array.Empty<double>();

            double[] result = new double[Count];
            double current = First;
            for (int i = 0; i < Count; i++)
            {
                result[i] = current;
                current *= Ratio;
            }
            return result;
        }
    }
}
