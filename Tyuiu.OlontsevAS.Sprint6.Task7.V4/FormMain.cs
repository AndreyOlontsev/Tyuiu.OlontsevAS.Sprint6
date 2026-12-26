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
            int columns = lines[0].Split(';').Length;
            int[,] data = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] parts = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    data[r, c] = Convert.ToInt32(parts[c].Trim());
                }
            }
            return data;
        }

        private void FillGrid(DataGridView grid, int[,] data)
        {
            int rows = data.GetLength(0);
            int columns = data.GetLength(1);
            grid.ColumnCount = columns;
            grid.RowCount = rows;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    grid.Rows[r].Cells[c].Value = data[r, c];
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
                int columns = dataGridViewOut_OAS.ColumnCount;
                List<string> lines = new List<string>();
                for (int r = 0; r < rows; r++)
                {
                    string[] rowVals = new string[columns];
                    for (int c = 0; c < columns; c++)
                    {
                        rowVals[c] = Convert.ToString(dataGridViewOut_OAS.Rows[r].Cells[c].Value) ?? "";
                    }
                    lines.Add(string.Join(";", rowVals));
                }
                File.WriteAllLines(saveFileDialogMatrix_OAS.FileName, lines);
                MessageBox.Show("Файл успешно сохранён.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ПИНб-26-1 Олонцев Андрей Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelTask_OAS_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxIn_OAS_Enter(object sender, EventArgs e)
        {

        }

        private void groupBoxTask_OAS_Enter(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanelButtons_OAS_Paint(object sender, PaintEventArgs e)
        {

        }

        private void saveFileDialogMatrix_OAS_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void openFileDialogTask_OAS_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}
