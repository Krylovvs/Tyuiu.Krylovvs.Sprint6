using Tyuiu.Krylovvs.Sprint6.Task3.V23.Lib;

namespace Tyuiu.Krylovvs.Sprint6.Task3.V23.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {       
        [TestMethod]
        public void TestMethod()
        {

            DataService ds = new DataService();

            int[,] Expected = ds.Calculate(new int[,]
            {
                { 0,-19,25,34,0},

                { -19,-16,1,-5,34},

                { 1,13,-5,-17,-5},

                { 3,-9,-15,-1,0},

                { 1,20,15,-5,31} 
            }
            );

            int[,] Actual = ds.Calculate(new int[,]
{
                { 0,-19,25,34,0},

                { -19,-16,1,-5,34},

                { 1,13,-5,-17,-5},

                { 3,-9,-15,-1,0},

                { 1,20,15,-5,31}
}
);

            CollectionAssert.AreEqual(Expected, Actual);
        }
    }
}
