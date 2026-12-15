using Bridge.Test.NUnit;

namespace Bridge.ClientTest.BasicCSharp
{
    // A nullable's arithmetic or comparison is written with and/or, which Lua binds looser than the operator around it
    [Category(Constants.MODULE_BASIC_CSHARP)]
    [TestFixture(TestNameFormat = "Nullable and/or grouping - {0}")]
    public class TestNullableLogicGrouping
    {
        [Test]
        public static void TestArithmeticComparedWithNull()
        {
            int? none = null;
            int? some = 1;
            float? noneFloat = null;
            Assert.True(none + 2 == null);
            Assert.False(none + 2 != null);
            Assert.True(null == none * 3);
            Assert.False(some + 2 == null);
            Assert.True(some - 2 != null);
            Assert.True(noneFloat / 2f == null);
            Assert.True(-none == null);
        }

        [Test]
        public static void TestArithmeticComparedWithAValue()
        {
            int? none = null;
            int? some = 1;
            Assert.False(none + 2 == some);
            Assert.True(some + 2 == 3);
            Assert.AreEqual(false, none * 2 == 2);
        }

        [Test]
        public static void TestComparisonWithAnd()
        {
            int? some = 1;
            var no = false;
            var yes = true;
            Assert.False(some + 1 > 0 && no);
            Assert.True(some + 1 > 0 && yes);
            Assert.False(no && some + 1 > 0);
            Assert.True(yes && some + 1 > 0);
        }

        [Test]
        public static void TestComparisonWithOrAndEquality()
        {
            int? some = 1;
            var no = false;
            var yes = true;
            Assert.True(no && some + 1 > 0 || yes);
            Assert.False(no && some + 1 > 0 || no);
            Assert.True(some + 1 > 0 == yes);
            Assert.False(some + 1 > 0 == no);
            Assert.True(some + 1 > 5 == no);
        }

        [Test]
        public static void TestUsedAsAnIfCondition()
        {
            int? none = null;
            var reached = false;
            if (none + 2 == null)
            {
                reached = true;
            }

            Assert.True(reached);
        }
    }
}
