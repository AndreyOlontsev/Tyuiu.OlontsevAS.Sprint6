using Tyuiu.OlontsevAS.Sprint6.Task2.V22.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task2.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;
            double[] wait = new double[11];
            for (int i = 0; i < 11; i++)
            {
                int x = start + i;
                double denom = Math.Cos(x) + x;
                wait[i] = (denom == 0) ? 0 : Math.Round((2 * x - 3) / denom + 5, 2);
            }
            double[] res = ds.GetMassFunction(start, stop);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
