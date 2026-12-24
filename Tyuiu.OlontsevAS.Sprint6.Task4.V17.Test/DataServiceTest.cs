using Tyuiu.OlontsevAS.Sprint6.Task4.V17.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task4.V17.Test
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
                double denom = x + 1.7;
                wait[i] = (Math.Abs(denom) < 1e-12)
                    ? 0
                    : Math.Round(Math.Sin(x) / denom - Math.Cos(x) * 4 * x - 6, 2);
            }
            double[] res = ds.GetMassFunction(start, stop);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
