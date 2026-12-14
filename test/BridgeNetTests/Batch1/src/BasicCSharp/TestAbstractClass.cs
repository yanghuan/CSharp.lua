using Bridge.Test.NUnit;

namespace Bridge.ClientTest.BasicCSharp
{
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Abstract types - {0}")]
    public class TestAbstractClass
    {
        private abstract class A
        {
            public int Data
            {
                get;
                set;
            }

            public abstract string GetString();
        }

        private class B : A
        {
            public override string GetString()
            {
                Data++;
                return "B";
            }
        }

        private class C : B
        {
            public override string GetString()
            {
                Data--;
                return "C";
            }
        }

        [Test(ExpectedCount = 3)]
        public static void TestB()
        {
            var b = new B();

            Assert.True(b != null, "Instance of B created");
            Assert.AreEqual("B", b.GetString(), "b.GetString() = 'B'");
            Assert.AreEqual(1, b.Data, "b.Data = 1");
        }

        [Test(ExpectedCount = 3)]
        public static void TestC()
        {
            var c = new C();

            Assert.True(c != null, "Instance of C created");
            Assert.AreEqual("C", c.GetString(), "c.GetString() = 'C'");
            Assert.AreEqual(-1, c.Data, "c.Data = -1");
        }

        [Test(ExpectedCount = 6)]
        public static void TestBC()
        {
            A b = new B();

            Assert.True(b != null, "Instance of B created as instance of A");
            Assert.AreEqual("B", b.GetString(), "b.GetString() = 'B'");
            Assert.AreEqual(1, b.Data, "b.Data = 1");

            A c = new C();
            Assert.True(c != null, "Instance of C created as instance of A");
            Assert.AreEqual("C", c.GetString(), "c.GetString() = 'C'");
            Assert.AreEqual(-1, c.Data, "c.Data = -1");
        }

        private abstract class Shape
        {
            public abstract int Sides
            {
                get;
            }

            public virtual string Colour
            {
                get;
            } = "grey";

            public string Describe()
            {
                return Sides + " " + this.Sides + " " + Colour;
            }
        }

        private class Square : Shape
        {
            public override int Sides
            {
                get
                {
                    return 4;
                }
            }

            public override string Colour
            {
                get
                {
                    return "red";
                }
            }
        }

        private class Plain : Shape
        {
            public override int Sides
            {
                get;
            } = 0;
        }

        [Test(ExpectedCount = 2)]
        public static void TestAbstractPropertyReadInItsOwnClass()
        {
            Assert.AreEqual("4 4 red", new Square().Describe(), "Square reads its own Sides and Colour");
            Assert.AreEqual("0 0 grey", new Plain().Describe(), "Plain reads its own Sides, Colour is the base one");
        }
    }
}