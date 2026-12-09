using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.MikhailovVN.Sprint6.Task5.V2.Lib;

namespace Tyuiu.MikhailovVN.Sprint6.Task5.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void FileTest1()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();
            string[] lines = { "1", "2", "3", "-1", "-2", "-3", "0", "5", "-5", "6", "-6", "7", "-7", "8", "-8", "9", "-9", "10", "-10", "0" };
            File.WriteAllLines(path, lines);

            double[] res = ds.LoadFromDataFile(path);
            double[] wait = { -1, -2, -3, -5, -6, -7, -8, -9, -10 };

            File.Delete(path);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
