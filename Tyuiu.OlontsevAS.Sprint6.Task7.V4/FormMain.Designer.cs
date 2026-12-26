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
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_OAS).BeginInit();
            groupBoxOut_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut_OAS).BeginInit();
            SuspendLayout();
            // 
            // panelTop_OAS
            // 
            panelTop_OAS.Controls.Add(groupBoxTask_OAS);
            panelTop_OAS.Controls.Add(flowLayoutPanelButtons_OAS);
            panelTop_OAS.Dock = DockStyle.Top;
            panelTop_OAS.Location = new Point(0, 0);
            panelTop_OAS.Margin = new Padding(3, 4, 3, 4);
            panelTop_OAS.Name = "panelTop_OAS";
            panelTop_OAS.Padding = new Padding(14, 13, 14, 8);
            panelTop_OAS.Size = new Size(1010, 180);
            panelTop_OAS.TabIndex = 1;
            // 
            // groupBoxTask_OAS
            // 
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Dock = DockStyle.Fill;
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(14, 13);
            groupBoxTask_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Name = "groupBoxTask_OAS";
            groupBoxTask_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Size = new Size(529, 159);
            groupBoxTask_OAS.TabIndex = 0;
            groupBoxTask_OAS.TabStop = false;
            groupBoxTask_OAS.Text = "Условие";
            groupBoxTask_OAS.Enter += groupBoxTask_OAS_Enter;
            // 
            // labelTask_OAS
            // 
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Location = new Point(3, 26);
            labelTask_OAS.Name = "labelTask_OAS";
            labelTask_OAS.Padding = new Padding(7, 3, 7, 3);
            labelTask_OAS.Size = new Size(523, 129);
            labelTask_OAS.TabIndex = 0;
            labelTask_OAS.Text = "Загрузить матрицу из InPutFileTask7V4.csv в dataGridViewIn. Во второй строке заменить числа, кратные 4, на 4. Вывести в dataGridViewOut и сохранить в OutPutFileTask7.csv.";
            labelTask_OAS.Click += labelTask_OAS_Click;
            // 
            // flowLayoutPanelButtons_OAS
            // 
            flowLayoutPanelButtons_OAS.Controls.Add(buttonOpenFile_OAS);
            flowLayoutPanelButtons_OAS.Controls.Add(buttonDone_OAS);
            flowLayoutPanelButtons_OAS.Controls.Add(buttonSaveFile_OAS);
            flowLayoutPanelButtons_OAS.Controls.Add(buttonHelp_OAS);
            flowLayoutPanelButtons_OAS.Dock = DockStyle.Right;
            flowLayoutPanelButtons_OAS.Location = new Point(543, 13);
            flowLayoutPanelButtons_OAS.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanelButtons_OAS.Name = "flowLayoutPanelButtons_OAS";
            flowLayoutPanelButtons_OAS.Padding = new Padding(11, 19, 0, 0);
            flowLayoutPanelButtons_OAS.Size = new Size(453, 159);
            flowLayoutPanelButtons_OAS.TabIndex = 1;
            flowLayoutPanelButtons_OAS.Paint += flowLayoutPanelButtons_OAS_Paint;
            // 
            // buttonOpenFile_OAS
            // 
            buttonOpenFile_OAS.BackColor = Color.IndianRed;
            buttonOpenFile_OAS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonOpenFile_OAS.Location = new Point(16, 24);
            buttonOpenFile_OAS.Margin = new Padding(5);
            buttonOpenFile_OAS.Name = "buttonOpenFile_OAS";
            buttonOpenFile_OAS.Size = new Size(100, 100);
            buttonOpenFile_OAS.TabIndex = 0;
            buttonOpenFile_OAS.Text = "Открыть файл";
            buttonOpenFile_OAS.UseVisualStyleBackColor = false;
            buttonOpenFile_OAS.Click += buttonOpenFile_OAS_Click;
            // 
            // buttonDone_OAS
            // 
            buttonDone_OAS.BackColor = Color.Salmon;
            buttonDone_OAS.Enabled = false;
            buttonDone_OAS.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonDone_OAS.Location = new Point(126, 24);
            buttonDone_OAS.Margin = new Padding(5);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(100, 100);
            buttonDone_OAS.TabIndex = 1;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // 
            // buttonSaveFile_OAS
            // 
            buttonSaveFile_OAS.BackColor = Color.LightSteelBlue;
            buttonSaveFile_OAS.Enabled = false;
            buttonSaveFile_OAS.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonSaveFile_OAS.Location = new Point(236, 24);
            buttonSaveFile_OAS.Margin = new Padding(5);
            buttonSaveFile_OAS.Name = "buttonSaveFile_OAS";
            buttonSaveFile_OAS.Size = new Size(100, 100);
            buttonSaveFile_OAS.TabIndex = 2;
            buttonSaveFile_OAS.Text = "Сохранить файл";
            buttonSaveFile_OAS.UseVisualStyleBackColor = false;
            buttonSaveFile_OAS.Click += buttonSaveFile_OAS_Click;
            // 
            // buttonHelp_OAS
            // 
            buttonHelp_OAS.BackColor = Color.YellowGreen;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonHelp_OAS.Location = new Point(346, 24);
            buttonHelp_OAS.Margin = new Padding(5);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(100, 100);
            buttonHelp_OAS.TabIndex = 3;
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // 
            // tableLayoutPanelGrids_OAS
            // 
            tableLayoutPanelGrids_OAS.ColumnCount = 2;
            tableLayoutPanelGrids_OAS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelGrids_OAS.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelGrids_OAS.Controls.Add(groupBoxIn_OAS, 0, 0);
            tableLayoutPanelGrids_OAS.Controls.Add(groupBoxOut_OAS, 1, 0);
            tableLayoutPanelGrids_OAS.Dock = DockStyle.Fill;
            tableLayoutPanelGrids_OAS.Location = new Point(0, 180);
            tableLayoutPanelGrids_OAS.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanelGrids_OAS.Name = "tableLayoutPanelGrids_OAS";
            tableLayoutPanelGrids_OAS.Padding = new Padding(9, 0, 9, 13);
            tableLayoutPanelGrids_OAS.RowCount = 1;
            tableLayoutPanelGrids_OAS.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelGrids_OAS.Size = new Size(1010, 503);
            tableLayoutPanelGrids_OAS.TabIndex = 0;
            // 
            // groupBoxIn_OAS
            // 
            groupBoxIn_OAS.Controls.Add(dataGridViewIn_OAS);
            groupBoxIn_OAS.Dock = DockStyle.Fill;
            groupBoxIn_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxIn_OAS.Location = new Point(14, 5);
            groupBoxIn_OAS.Margin = new Padding(5);
            groupBoxIn_OAS.Name = "groupBoxIn_OAS";
            groupBoxIn_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxIn_OAS.Size = new Size(486, 480);
            groupBoxIn_OAS.TabIndex = 0;
            groupBoxIn_OAS.TabStop = false;
            groupBoxIn_OAS.Text = "Ввод:";
            groupBoxIn_OAS.Enter += groupBoxIn_OAS_Enter;
            // 
            // dataGridViewIn_OAS
            // 
            dataGridViewIn_OAS.AllowUserToAddRows = false;
            dataGridViewIn_OAS.AllowUserToDeleteRows = false;
            dataGridViewIn_OAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn_OAS.BackgroundColor = Color.White;
            dataGridViewIn_OAS.ColumnHeadersHeight = 29;
            dataGridViewIn_OAS.ColumnHeadersVisible = false;
            dataGridViewIn_OAS.Dock = DockStyle.Fill;
            dataGridViewIn_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewIn_OAS.Location = new Point(3, 26);
            dataGridViewIn_OAS.Margin = new Padding(3, 4, 3, 4);
            dataGridViewIn_OAS.Name = "dataGridViewIn_OAS";
            dataGridViewIn_OAS.ReadOnly = true;
            dataGridViewIn_OAS.RowHeadersVisible = false;
            dataGridViewIn_OAS.RowHeadersWidth = 51;
            dataGridViewIn_OAS.Size = new Size(480, 450);
            dataGridViewIn_OAS.TabIndex = 0;
            // 
            // groupBoxOut_OAS
            // 
            groupBoxOut_OAS.Controls.Add(dataGridViewOut_OAS);
            groupBoxOut_OAS.Dock = DockStyle.Fill;
            groupBoxOut_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOut_OAS.Location = new Point(510, 5);
            groupBoxOut_OAS.Margin = new Padding(5);
            groupBoxOut_OAS.Name = "groupBoxOut_OAS";
            groupBoxOut_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxOut_OAS.Size = new Size(486, 480);
            groupBoxOut_OAS.TabIndex = 1;
            groupBoxOut_OAS.TabStop = false;
            groupBoxOut_OAS.Text = "Вывод:";
            // 
            // dataGridViewOut_OAS
            // 
            dataGridViewOut_OAS.AllowUserToAddRows = false;
            dataGridViewOut_OAS.AllowUserToDeleteRows = false;
            dataGridViewOut_OAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut_OAS.BackgroundColor = Color.White;
            dataGridViewOut_OAS.ColumnHeadersHeight = 29;
            dataGridViewOut_OAS.ColumnHeadersVisible = false;
            dataGridViewOut_OAS.Dock = DockStyle.Fill;
            dataGridViewOut_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewOut_OAS.Location = new Point(3, 26);
            dataGridViewOut_OAS.Margin = new Padding(3, 4, 3, 4);
            dataGridViewOut_OAS.Name = "dataGridViewOut_OAS";
            dataGridViewOut_OAS.ReadOnly = true;
            dataGridViewOut_OAS.RowHeadersVisible = false;
            dataGridViewOut_OAS.RowHeadersWidth = 51;
            dataGridViewOut_OAS.Size = new Size(480, 450);
            dataGridViewOut_OAS.TabIndex = 0;
            // 
            // openFileDialogTask_OAS
            // 
            openFileDialogTask_OAS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            openFileDialogTask_OAS.FileOk += openFileDialogTask_OAS_FileOk;
            // 
            // saveFileDialogMatrix_OAS
            // 
            saveFileDialogMatrix_OAS.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogMatrix_OAS.FileOk += saveFileDialogMatrix_OAS_FileOk;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1010, 683);
            Controls.Add(tableLayoutPanelGrids_OAS);
            Controls.Add(panelTop_OAS);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(866, 544);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7  | Вариант 4 | Олонцев А.С.";
            panelTop_OAS.ResumeLayout(false);
            groupBoxTask_OAS.ResumeLayout(false);
            flowLayoutPanelButtons_OAS.ResumeLayout(false);
            tableLayoutPanelGrids_OAS.ResumeLayout(false);
            groupBoxIn_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn_OAS).EndInit();
            groupBoxOut_OAS.ResumeLayout(false);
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
