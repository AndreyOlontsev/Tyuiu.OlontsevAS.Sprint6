using Tyuiu.OlontsevAS.Sprint6.Task6.V12.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task6.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "hello world WinForms arrow test power World");
                DataService ds = new DataService();
                string res = ds.CollectTextFromFile(path);
                Assert.AreEqual("world arrow power", res);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
