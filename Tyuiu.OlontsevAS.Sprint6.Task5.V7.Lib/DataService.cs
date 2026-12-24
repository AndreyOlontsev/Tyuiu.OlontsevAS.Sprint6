using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.OlontsevAS.Sprint6.Task5.V7.Lib
{
    public class DataService : ISprint6Task5V7
    {
        public double[] LoadFromDataFile(string path)
        {
            List<double> values = new List<double>();
            foreach (string line in File.ReadAllLines(path))
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    double num = double.Parse(line.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
                    num = Math.Round(num, 3);
                    if (num > 5)
                    {
                        values.Add(num);
                    }
                }
            }
            return values.ToArray();
        }
    }
}
