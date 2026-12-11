using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.Krylovvs.Sprint6.Task1.V16.Lib
{
    public class DataService : ISprint6Task1V16
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int Len = stopValue - startValue;
            double[] Res = new double[Len];

            for (int i = 0; i < Len; i++)
            {
                int x = startValue + i;
                if (x + 1.2 != 0) {
                    Res[i] = Math.Round((Math.Sin(x) / (x + 1.2)) + Math.Cos(x) * 7 * x - 2,2);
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
