using Tyuiu.MikhailovVN.Sprint6.Task1.V22.Lib;
namespace Tyuiu.MikhailovVN.Sprint6.Task1.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonDone_MVN_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_MVN.Text);
                int stopStep = Convert.ToInt32(textBoxStop_MVN.Text);

                string strLine;
                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_MVN.Text = "";
                textBoxResult_MVN.AppendText("+----------+---------+" + Environment.NewLine);
                textBoxResult_MVN.AppendText("|    X     |   f(x)  |" + Environment.NewLine);
                textBoxResult_MVN.AppendText("+----------+---------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("| {0,5:d}    | {1,7:f2} |", startStep, valueArray[i]);
                    textBoxResult_MVN.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult_MVN.AppendText("+----------+---------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonQuestion_MVN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИСТНб-26-1 Михайлов Валерий Николаевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
