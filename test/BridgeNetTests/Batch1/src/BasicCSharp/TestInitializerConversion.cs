using Bridge.Test.NUnit;
using System.Collections.Generic;

namespace Bridge.ClientTest.BasicCSharp
{
    // A value in an object or collection initializer goes through its user-defined conversion
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Initializer conversion - {0}")]
    public class TestInitializerConversion
    {
        public class Gold
        {
            public int Amount;

            public Gold(int amount)
            {
                Amount = amount;
            }

            public static implicit operator Gold(int amount)
            {
                return new Gold(amount);
            }
        }

        public class Purse
        {
            public Gold Coins { get; set; }
            public Gold Saved;
            public Gold Spent
            {
                set { SpentAmount = value.Amount; }
            }

            public int SpentAmount;

            public Gold this[int key]
            {
                set { Last = value.Amount + key; }
            }

            public int Last;
        }

        public class Pockets : List<Gold>
        {
            public void Add(string name, Gold gold)
            {
                Names.Add(name);
                Add(gold);
            }

            public List<string> Names = new List<string>();
        }

        [Test]
        public static void TestPropertyAndField()
        {
            var purse = new Purse { Coins = 5, Saved = 6 };
            Assert.AreEqual(5, purse.Coins.Amount);
            Assert.AreEqual(6, purse.Saved.Amount);
        }

        [Test]
        public static void TestSetterAndIndexer()
        {
            var purse = new Purse { Spent = 7, [10] = 8 };
            Assert.AreEqual(7, purse.SpentAmount);
            Assert.AreEqual(18, purse.Last);
        }

        [Test]
        public static void TestCollectionAdd()
        {
            var list = new List<Gold> { 3, 4 };
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(3, list[0].Amount);
            Assert.AreEqual(4, list[1].Amount);
        }

        [Test]
        public static void TestComplexElementAdd()
        {
            var pockets = new Pockets { { "left", 9 }, { "right", 2 } };
            Assert.AreEqual(2, pockets.Count);
            Assert.AreEqual(9, pockets[0].Amount);
            Assert.AreEqual(2, pockets[1].Amount);
            Assert.AreEqual("right", pockets.Names[1]);
        }

        [Test]
        public static void TestDictionary()
        {
            var map = new Dictionary<string, Gold> { { "a", 1 }, { "b", 2 } };
            Assert.AreEqual(1, map["a"].Amount);
            Assert.AreEqual(2, map["b"].Amount);
            var indexed = new Dictionary<string, Gold> { ["c"] = 3 };
            Assert.AreEqual(3, indexed["c"].Amount);
        }
    }
}
