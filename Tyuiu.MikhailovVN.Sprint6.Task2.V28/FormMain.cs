using Tyuiu.MikhailovVN.Sprint6.Task2.V28.Lib;
namespace Tyuiu.MikhailovVN.Sprint6.Task2.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void groupBoxTaskName_MVN_Enter(object sender, EventArgs e)
        {

        }

        private void buttonDone_MVN_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_MVN.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_MVN.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.dataGridViewFunction_MVN.Rows.Clear();

                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridViewFunction_MVN.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_MVN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИИПб-24-1 Михайлов В. Н.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}