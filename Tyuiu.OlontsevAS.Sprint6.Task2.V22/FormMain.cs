using Tyuiu.OlontsevAS.Sprint6.Task2.V22.Lib;


using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.OlontsevAS.Sprint6.Task2.V22
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private object buttonDone;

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


        private void chartFunction_Click(object sender, EventArgs e)
        {
            //
        }
        private void buttonDone_OAS_MouseEnter(object sender, EventArgs e)
        {
            buttonDone_OAS.BackColor = Color.Red;
        }

        private void buttonDone_OAS_MouseDown(object sender, MouseEventArgs e)
        {
            buttonDone_OAS.BackColor = Color.Blue;
        }
        private void buttonDone_OAS_MouseLeave(object sender, EventArgs e)
        {
            buttonDone_OAS.BackColor = Color.Green;
        }



        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ПИНб-26-1 Олонцев Андрей Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelTask_OAS_Click(object sender, EventArgs e)
        {

        }
    }
}
