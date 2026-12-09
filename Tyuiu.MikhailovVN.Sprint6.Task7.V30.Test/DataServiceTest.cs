using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.MikhailovVN.Sprint6.Task7.V30.Lib;

namespace Tyuiu.MikhailovVN.Sprint6.Task7.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void MatrixFileTest1()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();
            string[] lines =
            {
                "0;19;5;-3;-1;-1;-5;2;-16;3",
                "-8;-13;-18;4;-10;-15;19;-13;19;14",
                "-6;8;-18;-18;-7;1;-14;-9;18;-9",
                "-19;20;-9;20;-19;11;12;-15;1;1",
                "9;1;13;10;-13;-11;20;-17;-8;18",
                "-5;-18;4;1;10;-1;-11;-18;6;11",
                "5;-5;-16;-10;-6;4;17;15;-12;-10",
                "11;-16;10;17;-18;-6;-20;14;3;14",
                "-15;-18;15;6;-2;-3;1;-6;-7;-11",
                "4;3;-7;-18;8;7;5;18;20;2"
            };
            File.WriteAllLines(path, lines);

            int[,] res = ds.GetMatrix(path);
            int[,] wait =
            {
                { 8, 19, 5, -3, -1, -1, -5, 2, -16, 3 },
                { 8, -13, -18, 4, -10, -15, 19, -13, 19, 14 },
                { 8, 8, -18, -18, -7, 1, -14, -9, 18, -9 },
                { 8, 20, -9, 20, -19, 11, 12, -15, 1, 1 },
                { 8, 1, 13, 10, -13, -11, 20, -17, -8, 18 },
                { 8, -18, 4, 1, 10, -1, -11, -18, 6, 11 },
                { 8, -5, -16, -10, -6, 4, 17, 15, -12, -10 },
                { 8, -16, 10, 17, -18, -6, -20, 14, 3, 14 },
                { 8, -18, 15, 6, -2, -3, 1, -6, -7, -11 },
                { 4, 3, -7, -18, 8, 7, 5, 18, 20, 2 }
            };

            File.Delete(path);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
