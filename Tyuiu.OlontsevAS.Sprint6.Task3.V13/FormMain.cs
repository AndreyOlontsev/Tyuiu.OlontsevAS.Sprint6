using Tyuiu.OlontsevAS.Sprint6.Task3.V13.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task3.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        int[,] mtrx = new int[5, 5]
        {
            { -7, 34, -2, 25, 5 },
            { -16, -12, 30, -3, 17 },
            { 3, -15, 12, 5, -5 },
            { 17, 22, -3, 32, -11 },
            { 9, 28, 1, -9, -2 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            FillGrid(dataGridViewMatrix_OAS, mtrx);
        }

        private void buttonDone_OAS_Click(object sender, EventArgs e)
        {
            int[,] res = ds.Calculate(mtrx);
            FillGrid(dataGridViewResult_OAS, res);
        }

        private void FillGrid(DataGridView grid, int[,] data)
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            grid.ColumnCount = cols;
            grid.RowCount = rows;
            for (int i = 0; i < cols; i++)
            {
                grid.Columns[i].Width = 48;
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid.Rows[i].Cells[j].Value = data[i, j];
                }
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ПИНб-26-1 Олонцев Андрей Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void labelTask_OAS_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewResult_OAS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
