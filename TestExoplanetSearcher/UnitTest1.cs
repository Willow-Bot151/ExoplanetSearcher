using ExoplanetSearcher;
namespace TestExoplanetSearcher
{
    public class Testdev
    {
        [Fact]
        public void RecogniseNumber()
        {
            var searcher = new Searcher();
            Assert.True(searcher.RecogNum('5'));
        }
        [Fact]
        public void RecogniseAlpha()
        {
            var searcher = new Searcher();
            Assert.True(searcher.RecogAlpha('A'));
        }
        [Theory]
        [InlineData('A', 10)]
        [InlineData('Z', 35)]
        public void TestConvertAlphToNum(char character, int expected)
        {
            var searcher = new Searcher();
            Assert.Equal(expected, searcher.ConvertAlphaToNumber(character));

        }
        [Fact]
        public void TestConvertStringToNumArray()
        {
            var searcher = new Searcher();
            string testString = "ABC456";
            int[] expected = [10, 11, 12, 4, 5, 6];
            Assert.Equal(searcher.ConvertStringToNumArray(testString), expected);
        }
        [Theory]
        [MemberData(nameof(DataFindAverage))]
        public void TestFindAverage(List<int> NumReadings, int expected)
        {
            var searcher = new Searcher();
            Assert.Equal(expected, searcher.FindAverage(NumReadings));
        }
        public static IEnumerable<object[]> DataFindAverage()
        {
            yield return new object[] { new List<int> { 1, 1, 3, 5, 5 }, 3 };
            yield return new object[] { new List<int> { 10, 20, 30, 40, 50 }, 30 };
        }
    }
// handle errors, exoplanet calc




    // public class Testspec
    // {
    //     [Theory]
    //     [InlineData("665544554", false)]
    //     public void Test1(string readings, bool expected)
    //     {
    //         var searcher = new Searcher();
    //         Assert.Equal(expected, searcher.Search(readings));
    //     }
    // }
}

