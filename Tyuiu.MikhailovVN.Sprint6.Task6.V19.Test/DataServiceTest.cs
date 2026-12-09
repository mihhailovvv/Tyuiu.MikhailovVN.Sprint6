using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.MikhailovVN.Sprint6.Task6.V19.Lib;

namespace Tyuiu.MikhailovVN.Sprint6.Task6.V19.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void FileTest1()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();
            string[] lines =
            {
                "HqrXl jNJC VLjXpq PAlR NnhEZ MNfYeB",
                "TwlB vpZoG RwZn qdsTS RizdogMOZpCb",
                "GGLDMUi AWkgYPxilmC GqzgGQOdWpd",
                "fPF NR ztMvvn XVZeHq HIwMbmO pvjFv",
                "MvGuVH BsmobjdwMQ VkNPKjfSHmgKrU"
            };
            File.WriteAllLines(path, lines);

            string res = ds.CollectTextFromFile(path);
            string wait = "HqrXl PAlR TwlB AWkgYPxilmC";

            File.Delete(path);
            Assert.AreEqual(wait, res);
        }
    }
}
