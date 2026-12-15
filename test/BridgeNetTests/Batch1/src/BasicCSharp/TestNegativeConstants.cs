using Bridge.Test.NUnit;

namespace Bridge.ClientTest.BasicCSharp
{
    // Constants are written with a plain minus on every machine, whatever its regional format
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Negative constants - {0}")]
    public class TestNegativeConstants
    {
        private enum Level
        {
            Low = -5,
            Zero = 0,
            High = 5
        }

        private const int NoTarget = -1;
        private const long Floor = long.MinValue;

        private static int Add(int a, int b = -2)
        {
            return a + b;
        }

        [Test]
        public static void TestConstField()
        {
            Assert.AreEqual(-1, NoTarget);
            Assert.AreEqual(-3, NoTarget - 2);
        }

        [Test]
        public static void TestMinValues()
        {
            Assert.AreEqual(-2147483648, int.MinValue);
#if !__JIT__
            Assert.AreEqual("-9223372036854775808", Floor.ToString());
#endif
            Assert.True(Floor < 0);
        }

        [Test]
        public static void TestConstLocal()
        {
            const int offset = -7;
            const int folded = offset * 3;
            Assert.AreEqual(-7, offset);
            Assert.AreEqual(-21, folded);
        }

        [Test]
        public static void TestDefaultArgument()
        {
            Assert.AreEqual(8, Add(10));
            Assert.AreEqual(13, Add(10, 3));
        }

        [Test]
        public static void TestEnumMembers()
        {
            Assert.AreEqual(-5, (int)Level.Low);
            Assert.AreEqual(5, (int)Level.High);
            Assert.True(Level.Low < Level.Zero);
        }
    }
}
