using labatetss.ConsoleApp1;

namespace Exp3
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethodLength()
        {
            Segment segment = new Segment(1, 2, 4, 6);
            Assert.AreEqual(5, segment.Length(), 0.01);
        }

        [TestMethod]
        public void TestMethodPointOnSegment()
        {
            Segment segment = new Segment(0, 0, 4, 4);
            Assert.IsTrue(segment.ContainsPoint(2, 2));
        }

        [TestMethod]
        public void TestMethodPointOutside()
        {
            Segment segment = new Segment(0, 0, 4, 4);
            Assert.IsFalse(segment.ContainsPoint(5, 5));
        }

        [TestMethod]
        public void TestMethodSameLengthOk()
        {
            Segment a = new Segment(0, 0, 3, 4);
            Segment b = new Segment(1, 1, 6, 1);
            Assert.IsTrue(a.HasSameLength(b));
        }

        [TestMethod]
        public void TestMethodSameLengthNull()
        {
            Segment a = new Segment(0, 0, 3, 4);
            Assert.IsFalse(a.HasSameLength(null));
        }
    }
}