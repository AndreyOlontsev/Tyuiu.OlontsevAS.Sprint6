using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.OlontsevAS.Sprint6.Task5.V7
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
            ChartArea chartArea1 = new ChartArea();
            Series series1 = new Series();
            groupBoxTask_OAS = new GroupBox();
            labelTask_OAS = new Label();
            groupBoxGrid_OAS = new GroupBox();
            dataGridViewNums_OAS = new DataGridView();
            colIdx = new DataGridViewTextBoxColumn();
            colVal = new DataGridViewTextBoxColumn();
            groupBoxChart_OAS = new GroupBox();
            chartDiag_OAS = new Chart();
            buttonDone_OAS = new Button();
            buttonOpenFile_OAS = new Button();
            buttonHelp_OAS = new Button();
            openFileDialogTask_OAS = new OpenFileDialog();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxGrid_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_OAS).BeginInit();
            groupBoxChart_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiag_OAS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_OAS
            // 
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(16, 16);
            groupBoxTask_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Name = "groupBoxTask_OAS";
            groupBoxTask_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Size = new Size(869, 88);
            groupBoxTask_OAS.TabIndex = 5;
            groupBoxTask_OAS.TabStop = false;
            groupBoxTask_OAS.Text = "Условие";
            // 
            // labelTask_OAS
            // 
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Location = new Point(3, 26);
            labelTask_OAS.Name = "labelTask_OAS";
            labelTask_OAS.Padding = new Padding(7, 5, 7, 5);
            labelTask_OAS.Size = new Size(863, 58);
            labelTask_OAS.TabIndex = 0;
            labelTask_OAS.Text = "Прочитать данные из файла InPutFileTask5V7.txt. Вывести в DataGridView все числа больше 5 (округление до 3 знаков) и построить диаграмму.";
            labelTask_OAS.Click += labelTask_OAS_Click;
            // 
            // groupBoxGrid_OAS
            // 
            groupBoxGrid_OAS.Controls.Add(dataGridViewNums_OAS);
            groupBoxGrid_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxGrid_OAS.Location = new Point(16, 120);
            groupBoxGrid_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxGrid_OAS.Name = "groupBoxGrid_OAS";
            groupBoxGrid_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxGrid_OAS.Size = new Size(274, 427);
            groupBoxGrid_OAS.TabIndex = 4;
            groupBoxGrid_OAS.TabStop = false;
            groupBoxGrid_OAS.Text = "Числа > 5";
            // 
            // dataGridViewNums_OAS
            // 
            dataGridViewNums_OAS.AllowUserToAddRows = false;
            dataGridViewNums_OAS.AllowUserToDeleteRows = false;
            dataGridViewNums_OAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNums_OAS.BackgroundColor = Color.White;
            dataGridViewNums_OAS.ColumnHeadersHeight = 29;
            dataGridViewNums_OAS.Columns.AddRange(new DataGridViewColumn[] { colIdx, colVal });
            dataGridViewNums_OAS.Dock = DockStyle.Fill;
            dataGridViewNums_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewNums_OAS.Location = new Point(3, 26);
            dataGridViewNums_OAS.Margin = new Padding(3, 4, 3, 4);
            dataGridViewNums_OAS.Name = "dataGridViewNums_OAS";
            dataGridViewNums_OAS.ReadOnly = true;
            dataGridViewNums_OAS.RowHeadersVisible = false;
            dataGridViewNums_OAS.RowHeadersWidth = 51;
            dataGridViewNums_OAS.Size = new Size(268, 397);
            dataGridViewNums_OAS.TabIndex = 0;
            // 
            // colIdx
            // 
            colIdx.HeaderText = "№";
            colIdx.MinimumWidth = 6;
            colIdx.Name = "colIdx";
            colIdx.ReadOnly = true;
            // 
            // colVal
            // 
            colVal.HeaderText = "Значение";
            colVal.MinimumWidth = 6;
            colVal.Name = "colVal";
            colVal.ReadOnly = true;
            // 
            // groupBoxChart_OAS
            // 
            groupBoxChart_OAS.Controls.Add(chartDiag_OAS);
            groupBoxChart_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxChart_OAS.Location = new Point(306, 120);
            groupBoxChart_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxChart_OAS.Name = "groupBoxChart_OAS";
            groupBoxChart_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxChart_OAS.Size = new Size(578, 427);
            groupBoxChart_OAS.TabIndex = 3;
            groupBoxChart_OAS.TabStop = false;
            groupBoxChart_OAS.Text = "Диаграмма";
            // 
            // chartDiag_OAS
            // 
            chartArea1.Name = "ChartArea1";
            chartDiag_OAS.ChartAreas.Add(chartArea1);
            chartDiag_OAS.Dock = DockStyle.Fill;
            chartDiag_OAS.Location = new Point(3, 26);
            chartDiag_OAS.Margin = new Padding(3, 4, 3, 4);
            chartDiag_OAS.Name = "chartDiag_OAS";
            series1.ChartArea = "ChartArea1";
            series1.Color = Color.DarkOrange;
            series1.IsXValueIndexed = true;
            series1.Name = "Значения";
            chartDiag_OAS.Series.Add(series1);
            chartDiag_OAS.Size = new Size(572, 397);
            chartDiag_OAS.TabIndex = 0;
            // 
            // buttonDone_OAS
            // 
            buttonDone_OAS.BackColor = SystemColors.ActiveBorder;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.Location = new Point(16, 565);
            buttonDone_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(274, 51);
            buttonDone_OAS.TabIndex = 2;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // 
            // buttonOpenFile_OAS
            // 
            buttonOpenFile_OAS.BackColor = Color.DarkCyan;
            buttonOpenFile_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonOpenFile_OAS.Location = new Point(325, 565);
            buttonOpenFile_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonOpenFile_OAS.Name = "buttonOpenFile_OAS";
            buttonOpenFile_OAS.Size = new Size(274, 51);
            buttonOpenFile_OAS.TabIndex = 1;
            buttonOpenFile_OAS.Text = "Открыть файл";
            buttonOpenFile_OAS.UseVisualStyleBackColor = false;
            buttonOpenFile_OAS.Click += buttonOpenFile_OAS_Click;
            // 
            // buttonHelp_OAS
            // 
            buttonHelp_OAS.BackColor = Color.LightCoral;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.Location = new Point(619, 565);
            buttonHelp_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(265, 51);
            buttonHelp_OAS.TabIndex = 0;
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // 
            // openFileDialogTask_OAS
            // 
            openFileDialogTask_OAS.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 637);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonOpenFile_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxChart_OAS);
            Controls.Add(groupBoxGrid_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 5  | Вариант 7 | Олонцев А.С.";
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxGrid_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_OAS).EndInit();
            groupBoxChart_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartDiag_OAS).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_OAS;
        private Label labelTask_OAS;
        private GroupBox groupBoxGrid_OAS;
        private DataGridView dataGridViewNums_OAS;
        private DataGridViewTextBoxColumn colIdx;
        private DataGridViewTextBoxColumn colVal;
        private GroupBox groupBoxChart_OAS;
        private Chart chartDiag_OAS;
        private Button buttonDone_OAS;
        private Button buttonOpenFile_OAS;
        private Button buttonHelp_OAS;
        private OpenFileDialog openFileDialogTask_OAS;
    }
}
