using System;
using System.Collections.Generic;
using System.Text;

namespace labatetss.Exp1
{
    [TestClass]
    public sealed class Test1
    {
        static bool ContainsDigit(int number, char digit)
        {
            if (digit < '0' || digit > '9') return false;
            long abs = Math.Abs((long)number);
            return abs.ToString().Contains(digit);
        }

        [TestMethod]
        public void TestMethodContains()
        {
            Assert.IsTrue(ContainsDigit(12345, '3'));
        }

        [TestMethod]
        public void TestMethodNotContains()
        {
            Assert.IsFalse(ContainsDigit(12345, '9'));
        }

        [TestMethod]
        public void TestMethodNegative()
        {
            Assert.IsTrue(ContainsDigit(-2147483648, '8'));
        }

        [TestMethod]
        public void TestMethodZero()
        {
            Assert.IsTrue(ContainsDigit(0, '0'));
        }

        [TestMethod]
        public void TestMethodNotDigit()
        {
            Assert.IsFalse(ContainsDigit(123, 'a'));
        }
    }
}
