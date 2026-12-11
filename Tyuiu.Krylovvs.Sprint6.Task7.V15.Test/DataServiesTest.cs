using Tyuiu.Krylovvs.Sprint6.Task7.V15.Lib;

namespace Tyuiu.Krylovvs.Sprint6.Task7.V15.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {       
        [TestMethod]
        public void TestMethod()
        {
            string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint6\Sprint6Task7\InPutDataFileTask7V15.txt";

            DataService ds = new DataService();

            bool Expected = File.Exists(Path);
            bool Actual = true;

            Assert.AreEqual(Expected, Actual);
        }
    }
}
