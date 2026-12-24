using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.OlontsevAS.Sprint6.Task4.V17.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task4.V17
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

                chartFunction_OAS.Series[0].Points.Clear();
                textBoxResult_OAS.Text = "";

                for (int i = 0; i < valueArray.Length; i++)
                {
                    int x = startStep + i;
                    DataPoint pt = new DataPoint();
                    pt.SetValueXY(x, valueArray[i]);
                    pt.AxisLabel = x.ToString();
                    chartFunction_OAS.Series[0].Points.Add(pt);
                    textBoxResult_OAS.AppendText(valueArray[i] + Environment.NewLine);
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_OAS_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V17.txt");
                File.WriteAllText(path, textBoxResult_OAS.Text);
                MessageBox.Show($"Файл сохранён:\n{path}", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ПИНб-26-1 Олонцев А. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
