using Tyuiu.OlontsevAS.Sprint6.Task1.V25.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task1.V25.Test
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
                wait[i] = Math.Round((5 * x + 2.5) / (Math.Sin(x) - 2) + 2, 2);
            }
            double[] res = ds.GetMassFunction(start, stop);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
