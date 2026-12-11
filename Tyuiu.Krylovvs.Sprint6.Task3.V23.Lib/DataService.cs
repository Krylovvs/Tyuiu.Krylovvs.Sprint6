using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.Krylovvs.Sprint6.Task3.V23.Lib
{
    public class DataService : ISprint6Task3V23
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] Res = matrix;
            int[] Huh = new int[5];

            for (int i = 0; i < 5; i++)
            {
                Huh[i] = Res[1, i];
            }

            Array.Sort(Huh);

            for (int i = 0; i < 5; i++)
            {
                Res[1, i] = Huh[i];
            }

            return Res;
        }
    }
}
