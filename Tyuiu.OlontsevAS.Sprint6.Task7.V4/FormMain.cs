using Tyuiu.OlontsevAS.Sprint6.Task7.V4.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task7.V4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string openFilePath = "";

        private int[,] LoadFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .ToArray();
            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;
            int[,] data = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    data[i, j] = Convert.ToInt32(parts[j].Trim());
                }
            }
            return data;
        }

        private void FillGrid(DataGridView grid, int[,] data)
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            grid.ColumnCount = cols;
            grid.RowCount = rows;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid.Rows[i].Cells[j].Value = data[i, j];
                }
            }
        }

        private void buttonOpenFile_OAS_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_OAS.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_OAS.FileName;
                int[,] matrix = LoadFromFile(openFilePath);
                FillGrid(dataGridViewIn_OAS, matrix);
                buttonDone_OAS.Enabled = true;
            }
        }

        private void buttonDone_OAS_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(openFilePath))
            {
                int[,] res = ds.GetMatrix(openFilePath);
                FillGrid(dataGridViewOut_OAS, res);
                buttonSaveFile_OAS.Enabled = true;
            }
        }

        private void buttonSaveFile_OAS_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_OAS.FileName = "OutPutFileTask7.csv";
            if (saveFileDialogMatrix_OAS.ShowDialog() == DialogResult.OK)
            {
                int rows = dataGridViewOut_OAS.RowCount;
                int cols = dataGridViewOut_OAS.ColumnCount;
                List<string> lines = new List<string>();
                for (int i = 0; i < rows; i++)
                {
                    string[] rowVals = new string[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        rowVals[j] = Convert.ToString(dataGridViewOut_OAS.Rows[i].Cells[j].Value) ?? "";
                    }
                    lines.Add(string.Join(";", rowVals));
                }
                File.WriteAllLines(saveFileDialogMatrix_OAS.FileName, lines);
                MessageBox.Show("Файл успешно сохранён.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ПИНб-26-1 Олонцев А. С.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelTask_OAS_Click(object sender, EventArgs e)
        {

        }
    }
}
