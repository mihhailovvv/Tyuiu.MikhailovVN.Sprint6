using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MikhailovVN.Sprint6.Task5.V2.Lib;

namespace Tyuiu.MikhailovVN.Sprint6.Task5.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Task5", "InPutDataFileTask5V2.txt");

        private void buttonDone_MVN_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewNums_MVN.ColumnCount = 2;
                dataGridViewNums_MVN.Columns[0].Width = 30;
                dataGridViewNums_MVN.Columns[1].Width = 60;

                this.chartDiag_MVN.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartDiag_MVN.ChartAreas[0].AxisY.Title = "Ось Y";

                chartDiag_MVN.Series[0].Points.Clear();
                dataGridViewNums_MVN.Rows.Clear();

                double[] numsMass = new double[ds.len];
                numsMass = ds.LoadFromDataFile(path);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    dataGridViewNums_MVN.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                    chartDiag_MVN.Series[0].Points.AddXY(i, numsMass[i]);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка чтения файла или файл не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_MVN_Click(object sender, EventArgs e)
        {
            Process txt = new Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.StartInfo.UseShellExecute = true;
            txt.Start();
        }

        private void buttonHelp_MVN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИСТНб-26-1 Михайлов Валерий Николаевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
