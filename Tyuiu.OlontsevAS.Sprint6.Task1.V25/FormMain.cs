using Tyuiu.OlontsevAS.Sprint6.Task1.V25.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task1.V25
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

                textBoxResult_OAS.Text = "";
                textBoxResult_OAS.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_OAS.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_OAS.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i < valueArray.Length; i++)
                {
                    string strLine = string.Format("|{0,5:d}     |  {1,7:f2} | ", startStep, valueArray[i]);
                    textBoxResult_OAS.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult_OAS.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ПИНб-26-1 Олонцев Андрей Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void groupBoxResult_OAS_Enter(object sender, EventArgs e)
        {

        }

        private void groupBoxInput_OAS_Enter(object sender, EventArgs e)
        {

        }

        private void textBoxResult_OAS_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxResult_OAS_TextChanged_1(object sender, EventArgs e)
        {

        }
    }
}
