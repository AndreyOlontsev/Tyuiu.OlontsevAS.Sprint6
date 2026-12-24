using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.OlontsevAS.Sprint6.Task1.V25.Lib
{
    public class DataService : ISprint6Task1V25
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = Math.Sin(x) - 2;
                double y = (denom == 0) ? 0 : Math.Round((5 * x + 2.5) / denom + 2, 2);
                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}
