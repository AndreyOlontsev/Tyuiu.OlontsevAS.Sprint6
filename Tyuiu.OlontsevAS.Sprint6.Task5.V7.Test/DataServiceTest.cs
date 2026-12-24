using Tyuiu.OlontsevAS.Sprint6.Task5.V7.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task5.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(path, new[] { "-17", "5", "12", "12.89", "3.2", "35", "5.01" });
                DataService ds = new DataService();
                double[] res = ds.LoadFromDataFile(path);
                double[] wait = new[] { 12.0, 12.89, 35.0, 5.01 };
                CollectionAssert.AreEqual(wait, res);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
