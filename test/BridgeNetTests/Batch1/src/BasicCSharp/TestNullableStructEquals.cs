using Bridge.Test.NUnit;

namespace Bridge.ClientTest.BasicCSharp
{
    // A nullable struct with its own == compared with null
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Nullable struct compared with null - {0}")]
    public class TestNullableStructEquals
    {
        private struct Point
        {
            public int X;

            public Point(int x)
            {
                X = x;
            }

            public static bool operator ==(Point a, Point b)
            {
                return a.X == b.X;
            }

            public static bool operator !=(Point a, Point b)
            {
                return a.X != b.X;
            }

            public override bool Equals(object obj)
            {
                return obj is Point p && p.X == X;
            }

            public override int GetHashCode()
            {
                return X;
            }
        }

        // The other operand of these operators can be null, so they are called, as C# does, and are not lifted
        private struct Tag
        {
            public static int Calls;

            public static bool operator ==(Tag a, string b)
            {
                Calls++;
                return b == null;
            }

            public static bool operator !=(Tag a, string b)
            {
                Calls++;
                return b != null;
            }

            public static bool operator ==(string a, Tag b)
            {
                Calls++;
                return a == null;
            }

            public static bool operator !=(string a, Tag b)
            {
                Calls++;
                return a != null;
            }

            public override bool Equals(object obj)
            {
                return false;
            }

            public override int GetHashCode()
            {
                return 0;
            }
        }

        [Test]
        public static void TestNull()
        {
            Point? none = null;
            Assert.True(none == null);
            Assert.False(none != null);
            Assert.True(null == none);
            Assert.False(null != none);
        }

        [Test]
        public static void TestValue()
        {
            Point? some = new Point(1);
            Assert.False(some == null);
            Assert.True(some != null);
            Assert.False(null == some);
            Assert.True(null != some);
        }

        [Test]
        public static void TestOtherComparisons()
        {
            Point? a = new Point(1);
            Point? b = new Point(1);
            Point? none = null;
            Assert.True(a == b);
            Assert.False(a != b);
            Assert.False(a == none);
            Assert.True(a != none);
            Assert.True(a == new Point(1));
            Assert.True(a != new Point(2));
        }

        [Test]
        public static void TestInCondition()
        {
            Point? none = null;
            Point? some = new Point(3);
            int count = 0;
            if (none == null) count++;
            if (some != null) count++;
            if (some == null) count += 10;
            Assert.AreEqual(2, count);
        }

        [Test]
        public static void TestOperandThatCanBeNull()
        {
            var tag = new Tag();
            Tag.Calls = 0;
            Assert.True(tag == null);
            Assert.False(tag != null);
            Assert.True(null == tag);
            Assert.False(null != tag);
            Assert.True(tag == (string)null);
            Assert.True((string)null == tag);
            Assert.False(tag == "a");
            Assert.AreEqual(7, Tag.Calls);
        }
    }
}
