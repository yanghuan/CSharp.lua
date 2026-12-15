using Bridge.Test.NUnit;
using System;
using System.Collections.Generic;

namespace Bridge.ClientTest.BasicCSharp
{
    // A return with other statements after it in its block
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Return before other code - {0}")]
    public class TestReturnBeforeOtherCode
    {
        private static int calls;

        private static int Limit()
        {
            return 10;
        }

        private static void Touch()
        {
            calls++;
        }

        private static int InIf(bool flag)
        {
            if (flag)
            {
                return 1;
                Touch();
            }
            return 2;
        }

        private static int InLoop(int n)
        {
            for (int i = 0; i < n; i++)
            {
                return i + 10;
                Touch();
            }
            return -1;
        }

        private static int InWhile(int n)
        {
            while (n > 0)
            {
                return n;
                Touch();
            }
            return -1;
        }

        private static int InSwitch(int n)
        {
            switch (n)
            {
                case 1:
                    return 10;
                    Touch();
                default:
                    return 20;
            }
        }

        private static int ForStep(int step)
        {
            int total = 0;
            for (int i = 0; i < Limit(); i += step)
            {
                total += i + 1;
                return total;
            }
            return -1;
        }

        private static int ForStepWithContinue(int step)
        {
            int total = 0;
            for (int i = 0; i < Limit(); i += step)
            {
                if (i == 0)
                {
                    continue;
                }
                total += i;
                return total;
            }
            return -1;
        }

        private class Res : IDisposable
        {
            public void Dispose()
            {
                calls += 100;
            }
        }

        private static int InTry(int n)
        {
            try
            {
                if (n == 0)
                {
                    return 1;
                    Touch();
                }
                return 2;
                Touch();
            }
            catch (Exception)
            {
                return 3;
                Touch();
            }
            finally
            {
                Touch();
            }
        }

        private static int InCatch(int n)
        {
            try
            {
                if (n == 0)
                {
                    throw new Exception("x");
                }
                return 1;
            }
            catch (Exception)
            {
                return 3;
                Touch();
            }
        }

        private static int InUsing(int n)
        {
            using (var res = new Res())
            {
                return n;
                Touch();
            }
        }

        private static int AfterUsingVar(int n)
        {
            using var res = new Res();
            if (n > 0)
            {
                return n;
                Touch();
            }
            return -1;
            Touch();
        }

        private static int InLock(int n)
        {
            lock (typeof(TestReturnBeforeOtherCode))
            {
                return n;
                Touch();
            }
        }

        private static int Labeled(int n)
        {
            if (n > 0)
            {
                done:
                return n;
                Touch();
            }
            return 0;
        }

        private static int InBlock(int n)
        {
            {
                return n;
                Touch();
            }
        }

        private static int OutRef(int a, out int b, ref int c)
        {
            b = a * 2;
            c++;
            if (a > 0)
            {
                return a;
                Touch();
            }
            return 0;
            Touch();
        }

        private static IEnumerable<int> Iterator(int n)
        {
            yield return 1;
            if (n > 0)
            {
                yield break;
                Touch();
            }
            yield return 2;
        }

        [Test]
        public static void TestInIf()
        {
            calls = 0;
            Assert.AreEqual(1, InIf(true));
            Assert.AreEqual(2, InIf(false));
            Assert.AreEqual(0, calls);
        }

        [Test]
        public static void TestInLoop()
        {
            calls = 0;
            Assert.AreEqual(10, InLoop(3));
            Assert.AreEqual(-1, InLoop(0));
            Assert.AreEqual(5, InWhile(5));
            Assert.AreEqual(-1, InWhile(0));
            Assert.AreEqual(0, calls);
        }

        [Test]
        public static void TestInSwitch()
        {
            calls = 0;
            Assert.AreEqual(10, InSwitch(1));
            Assert.AreEqual(20, InSwitch(2));
            Assert.AreEqual(0, calls);
        }

        [Test]
        public static void TestForLoopStep()
        {
            Assert.AreEqual(1, ForStep(3));
            Assert.AreEqual(3, ForStepWithContinue(3));
        }

        [Test]
        public static void TestInLambda()
        {
            calls = 0;
            Func<int> f = () =>
            {
                return 5;
                Touch();
            };
            Assert.AreEqual(5, f());
            Assert.AreEqual(0, calls);
        }

        [Test]
        public static void TestInTry()
        {
            calls = 0;
            Assert.AreEqual(1, InTry(0));
            Assert.AreEqual(2, InTry(1));
            Assert.AreEqual(3, InCatch(0));
            Assert.AreEqual(1, InCatch(1));
            Assert.AreEqual(2, calls);
        }

        [Test]
        public static void TestInUsingAndLock()
        {
            calls = 0;
            Assert.AreEqual(5, InUsing(5));
            Assert.AreEqual(6, AfterUsingVar(6));
            Assert.AreEqual(-1, AfterUsingVar(0));
            Assert.AreEqual(7, InLock(7));
            Assert.AreEqual(300, calls);
        }

        [Test]
        public static void TestLabeledAndBlock()
        {
            calls = 0;
            Assert.AreEqual(4, Labeled(4));
            Assert.AreEqual(0, Labeled(0));
            Assert.AreEqual(8, InBlock(8));
            Assert.AreEqual(0, calls);
        }

        [Test]
        public static void TestOutAndRefParameters()
        {
            int b = 0;
            int c = 1;
            Assert.AreEqual(4, OutRef(4, out b, ref c));
            Assert.AreEqual(8, b);
            Assert.AreEqual(2, c);
            Assert.AreEqual(0, OutRef(0, out b, ref c));
        }

        [Test]
        public static void TestIterator()
        {
            calls = 0;
            var list = new List<int>(Iterator(1));
            Assert.AreEqual(1, list.Count);
            Assert.AreEqual(1, list[0]);
            Assert.AreEqual(2, new List<int>(Iterator(0)).Count);
            Assert.AreEqual(0, calls);
        }
    }
}
