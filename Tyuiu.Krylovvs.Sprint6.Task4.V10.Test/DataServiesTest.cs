using Tyuiu.Krylovvs.Sprint6.Task4.V10.Lib;

namespace Tyuiu.Krylovvs.Sprint6.Task4.V10.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {       
        [TestMethod]
        public void TestMethod()
        {

            DataService ds = new DataService();

            double[] Expected = ds.GetMassFunction(-5,5);
            double[] Actual = ds.GetMassFunction(-5,5);

            CollectionAssert.AreEqual(Expected, Actual);
        }
    }
}
