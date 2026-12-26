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
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4V17.txt";
                File.WriteAllText(path, textBoxResult_OAS.Text);
                DialogResult dialogResult = MessageBox.Show("Файл " + path + " сохранен успешно!\n Открыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }

            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ПИНб-26-1 Олонцев Андрей Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void labelTask_OAS_Click(object sender, EventArgs e)
        {

        }

        private void splitter1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }
    }
}
