using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.OlontsevAS.Sprint6.Task2.V22.Lib
{
    public class DataService : ISprint6Task2V22
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = Math.Cos(x) + x;
                double y = (denom == 0) ? 0 : Math.Round((2 * x - 3) / denom + 5, 2);
                valueArray[count] = y;
                count++;
            }

            return valueArray;
        }
    }
}
