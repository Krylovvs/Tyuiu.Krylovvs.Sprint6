using Tyuiu.Krylovvs.Sprint6.Task6.V29.Lib;

namespace Tyuiu.Krylovvs.Sprint6.Task6.V29.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {       
        [TestMethod]
        public void TestMethod()
        {
            string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint6\Sprint6Task6\InPutDataFileTask6V29.txt";

            DataService ds = new DataService();

            bool Expected = File.Exists(Path);
            bool Actual = true;

            Assert.AreEqual(Expected, Actual);
        }
    }
}
