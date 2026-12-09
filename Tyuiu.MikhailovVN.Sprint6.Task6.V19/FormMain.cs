using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.MikhailovVN.Sprint6.Task6.V19.Lib;

namespace Tyuiu.MikhailovVN.Sprint6.Task6.V19
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_MVN_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_MVN.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_MVN.FileName;
                textBoxIn_MVN.Text = File.ReadAllText(openFilePath);
                groupBoxIn_MVN.Text = groupBoxIn_MVN.Text + " " + openFileDialogTask_MVN.FileName;
                buttonDone_MVN.Enabled = true;
            }
        }

        private void buttonDone_MVN_Click(object sender, EventArgs e)
        {
            textBoxOut_MVN.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonHelp_MVN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИСТНб-26-1 Михайлов Владимир Николаевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
