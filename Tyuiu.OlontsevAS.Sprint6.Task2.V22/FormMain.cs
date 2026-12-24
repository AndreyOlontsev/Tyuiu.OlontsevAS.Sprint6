using Tyuiu.OlontsevAS.Sprint6.Task2.V22.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task2.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonDone_OAS_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_OAS.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_OAS.Text);
                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                dataGridViewFunction_OAS.Rows.Clear();
                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewFunction_OAS.Rows.Add(startStep, valueArray[i]);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ПИНб-26-1 Олонцев А. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
