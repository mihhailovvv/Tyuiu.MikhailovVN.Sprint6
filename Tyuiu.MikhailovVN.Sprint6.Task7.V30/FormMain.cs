using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MikhailovVN.Sprint6.Task7.V30.Lib;

namespace Tyuiu.MikhailovVN.Sprint6.Task7.V30
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask_MVN.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix_MVN.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
        }

        static int rows;
        static int colums;
        static string openFilePath;

        DataService ds = new DataService();

        // Метод чтения данных из файла (как в лекции)
        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);

            // Разделение на строки
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            // Определяем количество строк и столбцов
            rows = lines.Length;
            colums = lines[0].Split(';').Length;

            // Выделяем массив данных
            int[,] arrayValues = new int[rows, colums];

            // Заполняем массив данными
            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < colums; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }

            return arrayValues;
        }

        private void buttonOpenFile_MVN_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_MVN.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_MVN.FileName;

                int[,] arrayValues = new int[rows, colums];
                arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn_MVN.ColumnCount = colums;
                dataGridViewIn_MVN.RowCount = rows;
                dataGridViewOut_MVN.ColumnCount = colums;
                dataGridViewOut_MVN.RowCount = rows;

                // Задаем ширину столбцов
                for (int i = 0; i < colums; i++)
                {
                    dataGridViewIn_MVN.Columns[i].Width = 35;
                    dataGridViewOut_MVN.Columns[i].Width = 35;
                }

                // Добавляем данные в dataGridViewIn_MVN
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < colums; c++)
                    {
                        dataGridViewIn_MVN.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                groupBoxIn_MVN.Text = "Ввод: " + openFilePath;
                buttonDone_MVN.Enabled = true;
            }
        }

        private void buttonDone_MVN_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = new int[rows, colums];
            arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < colums; c++)
                {
                    dataGridViewOut_MVN.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile_MVN.Enabled = true;
        }

        private void buttonSaveFile_MVN_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_MVN.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_MVN.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialogMatrix_MVN.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix_MVN.FileName;

                FileInfo fileInfo = new FileInfo(path);
                if (fileInfo.Exists)
                {
                    File.Delete(path);
                }

                int rowsOut = dataGridViewOut_MVN.RowCount;
                int columnsOut = dataGridViewOut_MVN.ColumnCount;
                string str = "";

                for (int i = 0; i < rowsOut; i++)
                {
                    for (int j = 0; j < columnsOut; j++)
                    {
                        if (j != columnsOut - 1)
                        {
                            str = str + dataGridViewOut_MVN.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewOut_MVN.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void buttonHelp_MVN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИСТНб-26-1 Михайлов Валерий Николаевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
