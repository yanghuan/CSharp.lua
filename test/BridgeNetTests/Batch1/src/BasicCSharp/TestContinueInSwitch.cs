using Bridge.Test.NUnit;
using System.Collections.Generic;

namespace Bridge.ClientTest.BasicCSharp
{
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Continue in switch - {0}")]
    public class TestContinueInSwitch
    {
        [Test]
        public static void TestFor()
        {
            var list = new List<int>();
            for (var n = 1; n <= 3; n++)
            {
                switch (n)
                {
                    case 2:
                        continue;
                    default:
                        break;
                }
                list.Add(n);
            }
            Assert.AreDeepEqual(new int[] { 1, 3 }, list);
        }

        [Test]
        public static void TestForeach()
        {
            var list = new List<int>();
            foreach (var n in new List<int> { 1, 2, 3 })
            {
                switch (n)
                {
                    case 1:
                        continue;
                }
                list.Add(n);
            }
            Assert.AreDeepEqual(new int[] { 2, 3 }, list);
        }

        [Test]
        public static void TestWhile()
        {
            var list = new List<int>();
            var n = 0;
            while (n < 3)
            {
                n++;
                switch (n)
                {
                    case 3:
                        continue;
                }
                list.Add(n);
            }
            Assert.AreDeepEqual(new int[] { 1, 2 }, list);
        }

        [Test]
        public static void TestNestedSwitch()
        {
            var list = new List<int>();
            for (var n = 1; n <= 2; n++)
            {
                switch (n)
                {
                    case 1:
                        switch (n + 1)
                        {
                            case 2:
                                continue;
                        }
                        list.Add(-1);
                        break;
                }
                list.Add(n);
            }
            Assert.AreDeepEqual(new int[] { 2 }, list);
        }

        [Test]
        public static void TestInTry()
        {
            var list = new List<string>();
            for (var n = 1; n <= 2; n++)
            {
                try
                {
                    switch (n)
                    {
                        case 1:
                            continue;
                    }
                    list.Add("try " + n);
                }
                finally
                {
                    list.Add("finally " + n);
                }
            }
            Assert.AreDeepEqual(new string[] { "finally 1", "try 2", "finally 2" }, list);
        }

        [Test]
        public static void TestContinueOfInnerLoop()
        {
            var list = new List<string>();
            for (var n = 1; n <= 2; n++)
            {
                switch (n)
                {
                    case 1:
                        for (var i = 0; i < 2; i++)
                        {
                            if (i == 0)
                            {
                                continue;
                            }
                            list.Add("inner " + i);
                        }
                        break;
                }
                list.Add("outer " + n);
            }
            Assert.AreDeepEqual(new string[] { "inner 1", "outer 1", "outer 2" }, list);
        }
    }
}
