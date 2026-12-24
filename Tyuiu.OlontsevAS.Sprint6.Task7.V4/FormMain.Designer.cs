namespace Tyuiu.OlontsevAS.Sprint6.Task7.V4
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop_OAS = new Panel();
            groupBoxTask_OAS = new GroupBox();
            labelTask_OAS = new Label();
            flowLayoutPanelButtons_OAS = new FlowLayoutPanel();
            buttonOpenFile_OAS = new Button();
            buttonDone_OAS = new Button();
            buttonSaveFile_OAS = new Button();
            buttonHelp_OAS = new Button();
            tableLayoutPanelGrids_OAS = new TableLayoutPanel();
            groupBoxIn_OAS = new GroupBox();
            dataGridViewIn_OAS = new DataGridView();
            groupBoxOut_OAS = new GroupBox();
            dataGridViewOut_OAS = new DataGridView();
            openFileDialogTask_OAS = new OpenFileDialog();
            saveFileDialogMatrix_OAS = new SaveFileDialog();
            panelTop_OAS.SuspendLayout();
            groupBoxTask_OAS.SuspendLayout();
            flowLayoutPanelButtons_OAS.SuspendLayout();
            tableLayoutPanelGrids_OAS.SuspendLayout();
            groupBoxIn_OAS.SuspendLayout();
            groupBoxOut_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_OAS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_OAS).BeginInit();
            SuspendLayout();
            // openFileDialogTask_OAS
            openFileDialogTask_OAS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // saveFileDialogMatrix_OAS
            saveFileDialogMatrix_OAS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            // panelTop_OAS
            panelTop_OAS.Controls.Add(flowLayoutPanelButtons_OAS);
            panelTop_OAS.Controls.Add(groupBoxTask_OAS);
            panelTop_OAS.Dock = DockStyle.Top;
            panelTop_OAS.Location = new Point(0, 0);
            panelTop_OAS.Padding = new Padding(12, 10, 12, 6);
            panelTop_OAS.Size = new Size(884, 118);
            // groupBoxTask_OAS
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Dock = DockStyle.Fill;
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Text = "Условие";
            // labelTask_OAS
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Padding = new Padding(6, 2, 6, 2);
            labelTask_OAS.Text = "Загрузить матрицу из InPutFileTask7V4.csv в dataGridViewIn. Во второй строке заменить числа, кратные 4, на 4. Вывести в dataGridViewOut и сохранить в OutPutFileTask7.csv.";
            // flowLayoutPanelButtons_OAS
            flowLayoutPanelButtons_OAS.Controls.Add(buttonOpenFile_OAS);
            flowLayoutPanelButtons_OAS.Controls.Add(buttonDone_OAS);
            flowLayoutPanelButtons_OAS.Controls.Add(buttonSaveFile_OAS);
            flowLayoutPanelButtons_OAS.Controls.Add(buttonHelp_OAS);
            flowLayoutPanelButtons_OAS.Dock = DockStyle.Right;
            flowLayoutPanelButtons_OAS.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanelButtons_OAS.Padding = new Padding(10, 14, 0, 0);
            flowLayoutPanelButtons_OAS.Size = new Size(368, 102);
            flowLayoutPanelButtons_OAS.WrapContents = true;
            // buttonOpenFile_OAS
            buttonOpenFile_OAS.BackColor = Color.FromArgb(70, 130, 180);
            buttonOpenFile_OAS.FlatStyle = FlatStyle.Flat;
            buttonOpenFile_OAS.FlatAppearance.BorderSize = 0;
            buttonOpenFile_OAS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonOpenFile_OAS.ForeColor = Color.White;
            buttonOpenFile_OAS.Margin = new Padding(4);
            buttonOpenFile_OAS.Size = new Size(170, 34);
            buttonOpenFile_OAS.Text = "Открыть файл";
            buttonOpenFile_OAS.UseVisualStyleBackColor = false;
            buttonOpenFile_OAS.Click += buttonOpenFile_OAS_Click;
            // buttonDone_OAS
            buttonDone_OAS.BackColor = Color.DarkOrange;
            buttonDone_OAS.Enabled = false;
            buttonDone_OAS.FlatStyle = FlatStyle.Flat;
            buttonDone_OAS.FlatAppearance.BorderSize = 0;
            buttonDone_OAS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonDone_OAS.ForeColor = Color.White;
            buttonDone_OAS.Margin = new Padding(4);
            buttonDone_OAS.Size = new Size(170, 34);
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // buttonSaveFile_OAS
            buttonSaveFile_OAS.BackColor = Color.SeaGreen;
            buttonSaveFile_OAS.Enabled = false;
            buttonSaveFile_OAS.FlatStyle = FlatStyle.Flat;
            buttonSaveFile_OAS.FlatAppearance.BorderSize = 0;
            buttonSaveFile_OAS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonSaveFile_OAS.ForeColor = Color.White;
            buttonSaveFile_OAS.Margin = new Padding(4);
            buttonSaveFile_OAS.Size = new Size(170, 34);
            buttonSaveFile_OAS.Text = "Сохранить файл";
            buttonSaveFile_OAS.UseVisualStyleBackColor = false;
            buttonSaveFile_OAS.Click += buttonSaveFile_OAS_Click;
            // buttonHelp_OAS
            buttonHelp_OAS.BackColor = Color.DimGray;
            buttonHelp_OAS.FlatStyle = FlatStyle.Flat;
            buttonHelp_OAS.FlatAppearance.BorderSize = 0;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonHelp_OAS.ForeColor = Color.White;
            buttonHelp_OAS.Margin = new Padding(4);
            buttonHelp_OAS.Size = new Size(170, 34);
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // tableLayoutPanelGrids_OAS
            tableLayoutPanelGrids_OAS.ColumnCount = 2;
            tableLayoutPanelGrids_OAS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelGrids_OAS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelGrids_OAS.Controls.Add(groupBoxIn_OAS, 0, 0);
            tableLayoutPanelGrids_OAS.Controls.Add(groupBoxOut_OAS, 1, 0);
            tableLayoutPanelGrids_OAS.Dock = DockStyle.Fill;
            tableLayoutPanelGrids_OAS.Padding = new Padding(8, 0, 8, 10);
            tableLayoutPanelGrids_OAS.RowCount = 1;
            tableLayoutPanelGrids_OAS.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            // groupBoxIn_OAS
            groupBoxIn_OAS.Controls.Add(dataGridViewIn_OAS);
            groupBoxIn_OAS.Dock = DockStyle.Fill;
            groupBoxIn_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxIn_OAS.Margin = new Padding(4);
            groupBoxIn_OAS.Text = "Входная матрица";
            // dataGridViewIn_OAS
            dataGridViewIn_OAS.AllowUserToAddRows = false;
            dataGridViewIn_OAS.AllowUserToDeleteRows = false;
            dataGridViewIn_OAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_OAS.BackgroundColor = Color.White;
            dataGridViewIn_OAS.ColumnHeadersVisible = false;
            dataGridViewIn_OAS.Dock = DockStyle.Fill;
            dataGridViewIn_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewIn_OAS.ReadOnly = true;
            dataGridViewIn_OAS.RowHeadersVisible = false;
            // groupBoxOut_OAS
            groupBoxOut_OAS.Controls.Add(dataGridViewOut_OAS);
            groupBoxOut_OAS.Dock = DockStyle.Fill;
            groupBoxOut_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOut_OAS.Margin = new Padding(4);
            groupBoxOut_OAS.Text = "Выходная матрица";
            // dataGridViewOut_OAS
            dataGridViewOut_OAS.AllowUserToAddRows = false;
            dataGridViewOut_OAS.AllowUserToDeleteRows = false;
            dataGridViewOut_OAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_OAS.BackgroundColor = Color.White;
            dataGridViewOut_OAS.ColumnHeadersVisible = false;
            dataGridViewOut_OAS.Dock = DockStyle.Fill;
            dataGridViewOut_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewOut_OAS.ReadOnly = true;
            dataGridViewOut_OAS.RowHeadersVisible = false;
            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(884, 512);
            Controls.Add(tableLayoutPanelGrids_OAS);
            Controls.Add(panelTop_OAS);
            MinimumSize = new Size(760, 420);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Олонцев А. С. | ПИНб-26-1";
            panelTop_OAS.ResumeLayout(false);
            groupBoxTask_OAS.ResumeLayout(false);
            flowLayoutPanelButtons_OAS.ResumeLayout(false);
            tableLayoutPanelGrids_OAS.ResumeLayout(false);
            groupBoxIn_OAS.ResumeLayout(false);
            groupBoxOut_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_OAS).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_OAS).EndInit();
            ResumeLayout(false);
        }

        private Panel panelTop_OAS;
        private GroupBox groupBoxTask_OAS;
        private Label labelTask_OAS;
        private FlowLayoutPanel flowLayoutPanelButtons_OAS;
        private Button buttonOpenFile_OAS;
        private Button buttonDone_OAS;
        private Button buttonSaveFile_OAS;
        private Button buttonHelp_OAS;
        private TableLayoutPanel tableLayoutPanelGrids_OAS;
        private GroupBox groupBoxIn_OAS;
        private DataGridView dataGridViewIn_OAS;
        private GroupBox groupBoxOut_OAS;
        private DataGridView dataGridViewOut_OAS;
        private OpenFileDialog openFileDialogTask_OAS;
        private SaveFileDialog saveFileDialogMatrix_OAS;
    }
}
