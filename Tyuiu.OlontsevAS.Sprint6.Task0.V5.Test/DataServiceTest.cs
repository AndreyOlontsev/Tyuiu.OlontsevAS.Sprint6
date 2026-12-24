using Tyuiu.OlontsevAS.Sprint6.Task0.V5.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task0.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(5);
            Assert.AreEqual(-114.5, res);
        }
    }
}
