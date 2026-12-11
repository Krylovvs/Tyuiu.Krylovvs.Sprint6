using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.Krylovvs.Sprint6.Task6.V29.Lib
{
    public class DataService : ISprint6Task6V29
    {
        public string CollectTextFromFile(string path)
        {
            string Content = File.ReadAllText(path);

            char[] separators = { ' ', '\n',};
            string[] words = Content.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            var resultWords = words.Where(word => word.Contains('i', StringComparison.OrdinalIgnoreCase));

            return string.Join(" ", resultWords);
        }
    }
}
