using Bridge.Test.NUnit;
using System;
using System.Collections.Generic;

namespace Bridge.ClientTest.BasicCSharp
{
    // A return inside an if, a loop, a switch or a try after a using declaration
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Using declaration return - {0}")]
    public class TestUsingDeclarationReturn
    {
        private class Res : IDisposable
        {
            private readonly List<string> log;
            private readonly string name;

            public Res(List<string> log, string name)
            {
                this.log = log;
                this.name = name;
            }

            public void Dispose()
            {
                log.Add(name);
            }
        }

        private static int InIf(List<string> log, bool early)
        {
            using var d = new Res(log, "if");
            if (early)
            {
                return 1;
            }
            return 2;
        }

        private static int InLoop(List<string> log, int[] xs)
        {
            using var d = new Res(log, "loop");
            foreach (var x in xs)
            {
                if (x > 1)
                {
                    return x;
                }
            }
            return -1;
        }

        private static string InSwitch(List<string> log, int n)
        {
            using var d = new Res(log, "switch");
            switch (n)
            {
                case 1:
                    return "one";
                default:
                    if (n > 5)
                    {
                        return "big";
                    }
                    break;
            }
            return "other";
        }

        private static int InTry(List<string> log, bool early)
        {
            using var d = new Res(log, "try");
            try
            {
                if (early)
                {
                    return 1;
                }
            }
            finally
            {
                log.Add("finally");
            }
            return 2;
        }

        private static int TwoApart(List<string> log, bool early)
        {
            using var a = new Res(log, "a");
            log.Add("between");
            using var b = new Res(log, "b");
            if (early)
            {
                return 1;
            }
            return 2;
        }

        private static int Nested(List<string> log, bool early)
        {
            using var a = new Res(log, "outer");
            if (early)
            {
                using var b = new Res(log, "inner");
                if (early)
                {
                    return 1;
                }
            }
            return 2;
        }

        private static int Before(List<string> log, bool early)
        {
            if (early)
            {
                return 0;
            }
            using var d = new Res(log, "before");
            return 2;
        }

        private static int Lambdas(List<string> log)
        {
            using var d = new Res(log, "lambda");
            Func<int, int> f = x =>
            {
                if (x > 0)
                {
                    return x * 2;
                }
                return 0;
            };
            int Local(int x)
            {
                if (x > 0)
                {
                    return x + 1;
                }
                return 0;
            }
            if (f(3) == 6)
            {
                return f(4) + Local(1);
            }
            return 0;
        }

        private static int InLoopBody(List<string> log, List<int> xs)
        {
            var sum = 0;
            foreach (var x in xs)
            {
                using var d = new Res(log, "body" + x);
                if (x == 3)
                {
                    return sum;
                }
                sum += x;
            }
            return -1;
        }

        private static void Void(List<string> log, bool early)
        {
            using var d = new Res(log, "void");
            if (early)
            {
                log.Add("early");
                return;
            }
            log.Add("late");
        }

        [Test]
        public static void TestIf()
        {
            var log = new List<string>();
            Assert.AreEqual(1, InIf(log, true));
            Assert.AreEqual(2, InIf(log, false));
            Assert.AreDeepEqual(new[] { "if", "if" }, log);
        }

        [Test]
        public static void TestLoop()
        {
            var log = new List<string>();
            Assert.AreEqual(5, InLoop(log, new[] { 1, 5, 7 }));
            Assert.AreEqual(-1, InLoop(log, new[] { 0 }));
            Assert.AreDeepEqual(new[] { "loop", "loop" }, log);
        }

        [Test]
        public static void TestSwitch()
        {
            var log = new List<string>();
            Assert.AreEqual("one", InSwitch(log, 1));
            Assert.AreEqual("big", InSwitch(log, 9));
            Assert.AreEqual("other", InSwitch(log, 3));
            Assert.AreDeepEqual(new[] { "switch", "switch", "switch" }, log);
        }

        [Test]
        public static void TestTry()
        {
            var log = new List<string>();
            Assert.AreEqual(1, InTry(log, true));
            Assert.AreEqual(2, InTry(log, false));
            Assert.AreDeepEqual(new[] { "finally", "try", "finally", "try" }, log);
        }

        [Test]
        public static void TestTwoApart()
        {
            var log = new List<string>();
            Assert.AreEqual(1, TwoApart(log, true));
            Assert.AreEqual(2, TwoApart(log, false));
            Assert.AreDeepEqual(new[] { "between", "b", "a", "between", "b", "a" }, log);
        }

        [Test]
        public static void TestNested()
        {
            var log = new List<string>();
            Assert.AreEqual(1, Nested(log, true));
            Assert.AreEqual(2, Nested(log, false));
            Assert.AreDeepEqual(new[] { "inner", "outer", "outer" }, log);
        }

        [Test]
        public static void TestReturnBeforeTheDeclaration()
        {
            var log = new List<string>();
            Assert.AreEqual(0, Before(log, true));
            Assert.AreEqual(2, Before(log, false));
            Assert.AreDeepEqual(new[] { "before" }, log);
        }

        [Test]
        public static void TestLambdaAndLocalFunction()
        {
            var log = new List<string>();
            Assert.AreEqual(10, Lambdas(log));
            Assert.AreDeepEqual(new[] { "lambda" }, log);
        }

        [Test]
        public static void TestInLoopBody()
        {
            var log = new List<string>();
            Assert.AreEqual(3, InLoopBody(log, new List<int> { 1, 2, 3, 4 }));
            Assert.AreDeepEqual(new[] { "body1", "body2", "body3" }, log);
        }

        [Test]
        public static void TestVoid()
        {
            var log = new List<string>();
            Void(log, true);
            Void(log, false);
            Assert.AreDeepEqual(new[] { "early", "void", "late", "void" }, log);
        }
    }
}
