using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.OlontsevAS.Sprint6.Task5.V7.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task5.V7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = @"C:\Users\andre\source\repos\Tyuiu.OlontsevAS.Sprint6\Tyuiu.OlontsevAS.Sprint6.Task5.V7\InPutFileTask5V7.txt";

        private void buttonDone_OAS_Click(object sender, EventArgs e)
        {
            

            try
            {
                double[] nums = ds.LoadFromDataFile(path);
                dataGridViewNums_OAS.Rows.Clear();
                chartDiag_OAS.Series[0].Points.Clear();

                for (int i = 0; i < nums.Length; i++)
                {
                    dataGridViewNums_OAS.Rows.Add(i + 1, nums[i]);
                    DataPoint pt = new DataPoint();
                    pt.SetValueXY(i + 1, nums[i]);
                    pt.AxisLabel = (i + 1).ToString();
                    chartDiag_OAS.Series[0].Points.Add(pt);
                }
            }
            catch
            {
                MessageBox.Show("Не удалось прочитать файл InPutFileTask5V7.txt", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_OAS_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_OAS.ShowDialog() == DialogResult.OK)
            {
                path = openFileDialogTask_OAS.FileName;
                buttonDone_OAS_Click(sender, e);
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ПИНб-26-1 Олонцев Андрей Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelTask_OAS_Click(object sender, EventArgs e)
        {

        }
    }
}
