using Bridge.Test.NUnit;
using System.Collections.Generic;

namespace Bridge.ClientTest.BasicCSharp
{
    // A conditional on the right side of a compound assignment to an array element or a property
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Compound assignment with a conditional - {0}")]
    public class TestCompoundAssignmentConditional
    {
        private int value;
        public int Value { get { return value; } set { this.value = value; } }

        private static int count;
        public static int Count { get { return count; } set { count = value; } }

        [Test]
        public static void TestArrayElement()
        {
            var yes = true;
            var no = false;
            var numbers = new int[2];
            numbers[0] = 5;
            numbers[0] += yes ? 1 : 0;
            Assert.AreEqual(6, numbers[0]);
            numbers[1] = 5;
            numbers[1] -= no ? 1 : 2;
            Assert.AreEqual(3, numbers[1]);
        }

        [Test]
        public static void TestListAndDictionary()
        {
            var yes = true;
            var list = new List<int> { 5 };
            list[0] *= yes ? 2 : 3;
            Assert.AreEqual(10, list[0]);
            var map = new Dictionary<int, int> { [1] = 5 };
            map[1] += yes ? 1 : 0;
            Assert.AreEqual(6, map[1]);
        }

        [Test]
        public static void TestMultidimensionalArray()
        {
            var yes = true;
            var grid = new int[2, 2];
            grid[1, 1] += yes ? 4 : 0;
            Assert.AreEqual(4, grid[1, 1]);
        }

        [Test]
        public static void TestProperty()
        {
            var no = false;
            var p = new TestCompoundAssignmentConditional { Value = 5 };
            p.Value += no ? 1 : 3;
            Assert.AreEqual(8, p.Value);
            Count = 5;
            Count += no ? 1 : 3;
            Assert.AreEqual(8, Count);
        }

        [Test]
        public static void TestString()
        {
            var yes = true;
            var words = new string[] { "a" };
            words[0] += yes ? "x" : "y";
            Assert.AreEqual("ax", words[0]);
        }

        [Test]
        public static void TestUsedAsValue()
        {
            var yes = true;
            var numbers = new int[] { 5 };
            var result = numbers[0] += yes ? 1 : 0;
            Assert.AreEqual(6, result);
            Assert.AreEqual(6, numbers[0]);
        }

        [Test]
        public static void TestBinaryOnTheRight()
        {
            var numbers = new int[] { 10 };
            numbers[0] -= 3 - 2;
            Assert.AreEqual(9, numbers[0]);
        }
    }
}
