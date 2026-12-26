using Tyuiu.OlontsevAS.Sprint6.Task6.V12.Lib;

namespace Tyuiu.OlontsevAS.Sprint6.Task6.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string openFilePath = "";

        private void buttonOpenFile_OAS_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_OAS.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_OAS.FileName;
                textBoxIn_OAS.Text = File.ReadAllText(openFilePath);
                buttonDone_OAS.Enabled = true;
            }
        }

        private void buttonDone_OAS_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(openFilePath))
            {
                textBoxOut_OAS.Text = ds.CollectTextFromFile(openFilePath);
            }
        }

        private void buttonHelp_OAS_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ПИНб-26-1 Олонцев Андрей Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void groupBoxTask_OAS_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBoxOut_OAS_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
