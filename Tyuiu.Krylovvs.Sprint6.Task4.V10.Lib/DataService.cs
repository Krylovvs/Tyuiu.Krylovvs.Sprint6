using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.Krylovvs.Sprint6.Task4.V10.Lib
{
    public class DataService : ISprint6Task4V10
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int Len = stopValue - startValue;
            double[] Res = new double[Len];

            for (int i = 0; i < Len; i++)
            {
                int x = startValue + i;
                if (Math.Sin(x) + 3 != 0) {
                    Res[i] = ((5 * x + 2.5)/(Math.Sin(x) + 3)) + 2 * x + Math.Cos(x);
                }
                else
                {
                    Res[i] = 0;
                }
            }

            return Res;
        }
    }
}
