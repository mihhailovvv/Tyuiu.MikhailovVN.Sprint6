using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MikhailovVN.Sprint6.Task7.V30.Lib
{
    public class DataService : ISprint6Task7V30
    {
        public int[,] GetMatrix(string path)
        {
            string fileData = File.ReadAllText(path);

            // Разбиваем файл на строки (учитывая разные переводы строк)
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, columns];

            // Заполняем матрицу из CSV-файла
            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    matrix[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }

            // В первом столбце (индекс 0) меняем значения, не равные 4, на 8
            for (int r = 0; r < rows; r++)
            {
                if (matrix[r, 0] != 4)
                {
                    matrix[r, 0] = 8;
                }
            }

            return matrix;
        }
    }
}
