using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System;
using System.Windows.Forms;
using Tyuiu.MikhailovVN.Sprint6.Task3.V19.Lib;

namespace Tyuiu.MikhailovVN.Sprint6.Task3.V19
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5] {
            {   4,  32, -20,  27,  21 },
            {  17,  15,  -1,  -2,  -1 },
            {  -3,  18,  12,  10,  29 },
            {   7, -15,   2,  -8,  12 },
            { -10,  25,   5,  27,  21 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrix_MVN.ColumnCount = columns;
            dataGridViewMatrix_MVN.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix_MVN.Columns[i].Width = 35;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_MVN.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_MVN_Click(object sender, EventArgs e)
        {
            int[,] resMtrx = ds.Calculate(mtrx);

            int rows = resMtrx.GetUpperBound(0) + 1;
            int columns = resMtrx.Length / rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_MVN.Rows[i].Cells[j].Value = Convert.ToString(resMtrx[i, j]);
                }
            }

            textBoxResult_MVN.Text = "Выполнено!";
        }

        private void buttonHelp_MVN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИСТНб-26-1 Михайлов В. Н.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
