using System;
using System.Collections.Generic;
using System.Text;

namespace labatetss.Exp2
{
    [TestClass]
    public sealed class Test1
    {
        static double Distance(double x1, double y1, double x2, double y2, int precision)
        {
            if (precision < 0 || precision > 15) return -1;
            double dx = x2 - x1;
            double dy = y2 - y1;
            double dist = Math.Sqrt(dx * dx + dy * dy);
            return Math.Round(dist, precision, MidpointRounding.AwayFromZero);
        }

        [TestMethod]
        public void TestMethod1()
        {
            Assert.AreEqual(5, Distance(0, 0, 3, 4, 2));
        }

        [TestMethod]
        public void TestMethod2()
        {
            Assert.AreEqual(1.41, Distance(0, 0, 1, 1, 2), 0.01);
        }

        [TestMethod]
        public void TestMethodSamePoint()
        {
            Assert.AreEqual(0, Distance(2.5, -1, 2.5, -1, 3));
        }

        [TestMethod]
        public void TestMethodNegativePrecision()
        {
            Assert.AreEqual(-1, Distance(0, 0, 1, 1, -1));
        }
    }
}
