using labatetss.ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Text;

namespace labatetss.Exp4
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethodArray()
        {
            double[] expected = new double[] { 2, 6, 18, 54 };
            GeometricProgression gp = new GeometricProgression(2, 4, 3);
            CollectionAssert.AreEqual(expected, gp.ToArray());
        }

        [TestMethod]
        public void TestMethodSum()
        {
            GeometricProgression gp = new GeometricProgression(2, 4, 3);
            Assert.AreEqual(80, gp.Sum(), 0.01);
        }

        [TestMethod]
        public void TestMethodRatioOne()
        {
            GeometricProgression gp = new GeometricProgression(5, 4, 1);
            Assert.AreEqual(20, gp.Sum(), 0.01);
        }

        [TestMethod]
        public void TestMethodNegativeCount()
        {
            GeometricProgression gp = new GeometricProgression(2, -1, 3);
            CollectionAssert.AreEqual(Array.Empty<double>(), gp.ToArray());
            Assert.AreEqual(0, gp.Sum());
        }
    }
}
