using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.Krylovvs.Sprint6.Task2.V19.Lib
{
    public class DataService : ISprint6Task2V19
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int Len = stopValue - startValue;
            double[] Res = new double[Len];

            for (int i = 0; i < Len; i++)
            {
                int x = startValue + i;
                if (x + 1.7 != 0) {
                    Res[i] = (Math.Sin(x) / (x + 1.7)) + Math.Cos(x) * 4 * x - 6;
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
