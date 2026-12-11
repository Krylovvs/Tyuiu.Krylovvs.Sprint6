using Tyuiu.Krylovvs.Sprint6.Task5.V3.Lib;

namespace Tyuiu.Krylovvs.Sprint6.Task5.V3.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {       
        [TestMethod]
        public void TestMethod()
        {
            string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint6\Sprint6Task5\InPutDataFileTask5V3.txt";

            DataService ds = new DataService();

            double[] Expected = ds.LoadFromDataFile(Path);
            double[] Actual = ds.LoadFromDataFile(Path);

            CollectionAssert.AreEqual(Expected, Actual);
        }
    }
}
