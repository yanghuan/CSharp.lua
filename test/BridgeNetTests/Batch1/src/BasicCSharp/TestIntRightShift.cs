using Bridge.Test.NUnit;

namespace Bridge.ClientTest.BasicCSharp
{
    // The right shift of a signed int keeps the sign
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Int right shift - {0}")]
    public class TestIntRightShift
    {
        [Test]
        public static void TestNegative()
        {
            int a = -8;
            Assert.AreEqual(-4, a >> 1);
            Assert.AreEqual(-1, a >> 3);
            Assert.AreEqual(-1, a >> 30);
            int b = -1;
            Assert.AreEqual(-1, b >> 1);
            int c = int.MinValue;
            Assert.AreEqual(-1073741824, c >> 1);
            Assert.AreEqual(-1, c >> 31);
        }

        [Test]
        public static void TestPositive()
        {
            int a = 8;
            Assert.AreEqual(4, a >> 1);
            Assert.AreEqual(0, a >> 4);
            int b = int.MaxValue;
            Assert.AreEqual(1073741823, b >> 1);
        }

        [Test]
        public static void TestCountIsTakenModulo32()
        {
            int a = -5;
            int count = 33;
            Assert.AreEqual(-3, a >> count);
            int b = 64;
            Assert.AreEqual(-5, a >> b);
        }

        [Test]
        public static void TestCompoundAssignment()
        {
            int a = -16;
            a >>= 2;
            Assert.AreEqual(-4, a);
            int[] numbers = { -9 };
            numbers[0] >>= 1;
            Assert.AreEqual(-5, numbers[0]);
        }

        [Test]
        public static void TestSmallerTypes()
        {
            short s = -8;
            Assert.AreEqual(-4, s >> 1);
            sbyte sb = -8;
            Assert.AreEqual(-4, sb >> 1);
            byte by = 200;
            Assert.AreEqual(100, by >> 1);
            ushort us = 60000;
            Assert.AreEqual(30000, us >> 1);
        }

        [Test]
        public static void TestUnsignedStaysLogical()
        {
            uint u = 4294967288;
            Assert.AreEqual(2147483644u, u >> 1);
        }

        [Test]
        public static void TestNullable()
        {
            int? n = -8;
            Assert.AreEqual(-4, n >> 1);
            int? none = null;
            Assert.AreEqual(null, none >> 1);
        }
    }
}
