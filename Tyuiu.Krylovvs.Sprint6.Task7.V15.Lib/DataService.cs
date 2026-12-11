using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.Krylovvs.Sprint6.Task7.V15.Lib
{
    public class DataService : ISprint6Task7V15
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path)
                                 .Where(line => !string.IsNullOrWhiteSpace(line))
                                 .ToArray();

            int rows = lines.Length;
            char[] separators = { ';', ',' };
            int cols = lines[0].Split(separators, StringSplitOptions.RemoveEmptyEntries).Length;

            int[,] matrix = new int[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(separators, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = int.Parse(values[j].Trim());
                }
            }
     
            int targetCol = 6;
            if (cols > targetCol)
            {
                for (int i = 0; i < rows; i++)
                {
                    if (matrix[i, targetCol] < 10 && matrix[i, targetCol] % 3 == 0)
                    {
                        matrix[i, targetCol] = 3;
                    }
                }
            }

            return matrix;
        }
    }
}
