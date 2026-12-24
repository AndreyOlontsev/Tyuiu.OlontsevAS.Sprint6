using Tyuiu.OlontsevAS.Sprint6.Task7.V4.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task7.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(path, new[]
                {
                    "1;2;3;8",
                    "8;5;12;7",
                    "4;6;9;16"
                });
                DataService ds = new DataService();
                int[,] res = ds.GetMatrix(path);
                int[,] wait = new int[,]
                {
                    { 1, 2, 3, 8 },
                    { 4, 5, 4, 7 },
                    { 4, 6, 9, 16 }
                };
                CollectionAssert.AreEqual(wait, res);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
