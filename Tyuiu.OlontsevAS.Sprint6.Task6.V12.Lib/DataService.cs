using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.OlontsevAS.Sprint6.Task6.V12.Lib
{
    public class DataService : ISprint6Task6V12
    {
        public string CollectTextFromFile(string path)
        {
            List<string> result = new List<string>();
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string word in words)
                    {
                        if (word.Contains('w'))
                        {
                            result.Add(word);
                        }
                    }
                }
            }
            return string.Join(" ", result);
        }
    }
}
