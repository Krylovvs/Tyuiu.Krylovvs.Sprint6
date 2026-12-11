using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.Krylovvs.Sprint6.Task5.V3.Lib
{
    public class DataService : ISprint6Task5V3
    {
        public double[] LoadFromDataFile(string path)
        {
            string Content = File.ReadAllText(path);

            string[] Huh = Content.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            var numbers = new List<double>();

            foreach (string h in Huh)
            {

                string normalized = h.Replace(',', '.');

                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                {
                    numbers.Add(value);
                }
            }

            return numbers.ToArray();
        }
    }
}
