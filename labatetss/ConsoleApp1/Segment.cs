using System;
using System.Collections.Generic;
using System.Text;

namespace labatetss.ConsoleApp1
{
    public class Segment
    {
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }

        public Segment() { }

        public Segment(double x1, double y1, double x2, double y2)
        {
            X1 = x1;
            Y1 = y1;
            X2 = x2;
            Y2 = y2;
        }

        public double Length()
        {
            double dx = X2 - X1;
            double dy = Y2 - Y1;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public bool ContainsPoint(double x, double y)
        {
            const double eps = 1e-9;
            double dx = X2 - X1;
            double dy = Y2 - Y1;

            if (Math.Abs(dx) <= eps && Math.Abs(dy) <= eps)
                return Math.Abs(x - X1) <= eps && Math.Abs(y - Y1) <= eps;

            double cross = (x - X1) * dy - (y - Y1) * dx;
            if (Math.Abs(cross) > eps * Math.Max(1.0, Length()))
                return false;

            return x >= Math.Min(X1, X2) - eps && x <= Math.Max(X1, X2) + eps &&
                   y >= Math.Min(Y1, Y2) - eps && y <= Math.Max(Y1, Y2) + eps;
        }

        public bool HasSameLength(Segment other)
        {
            if (other == null) return false;
            return Math.Abs(Length() - other.Length()) <= 1e-9;
        }
    }
}
