using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.OlontsevAS.Sprint6.Task4.V17.Lib
{
    public class DataService : ISprint6Task4V17
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = x + 1.7;
                double y = (Math.Abs(denom) < 1e-12)
                    ? 0
                    : Math.Round(Math.Sin(x) / denom - Math.Cos(x) * 4 * x - 6, 2);
                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}
