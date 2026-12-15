using Bridge.Test.NUnit;
using System;

namespace Bridge.ClientTest.CSharp7
{
    // A lambda that returns nothing, with an expression body that calls a method with an out argument
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Lambda with an out argument call - {0}")]
    public class TestOutCallLambda
    {
        private class Counter
        {
            public int Value { get; set; }
        }

        private static int calls;
        private static int last;

        private static bool TryDouble(int key, out int value)
        {
            calls++;
            value = key * 2;
            return key > 0;
        }

        [Test]
        public static void TestDiscard()
        {
            calls = 0;
            Action a = () => TryDouble(3, out _);
            a();
            a();
            Assert.AreEqual(2, calls);
        }

        [Test]
        public static void TestOutVariable()
        {
            calls = 0;
            Action<int> b = k => TryDouble(k, out var v);
            b(4);
            Assert.AreEqual(1, calls);
        }

        [Test]
        public static void TestOutField()
        {
            calls = 0;
            last = 0;
            Action<int> c = k => TryDouble(k, out last);
            c(5);
            Assert.AreEqual(1, calls);
            Assert.AreEqual(10, last);
        }

        [Test]
        public static void TestOutLocal()
        {
            calls = 0;
            int found = 0;
            Action<int> d = k => TryDouble(k, out found);
            d(6);
            Assert.AreEqual(12, found);
        }

        [Test]
        public static void TestInitializer()
        {
            Action e = () => new Counter { Value = 1 };
            e();
            Assert.True(true, "A lambda that only makes an object with an initializer runs");
        }

        [Test]
        public static void TestReturningLambda()
        {
            Func<int, bool> f = k => TryDouble(k, out last);
            Assert.True(f(2));
            Assert.False(f(-1));
        }
    }
}
