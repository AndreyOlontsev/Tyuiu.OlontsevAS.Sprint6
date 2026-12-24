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
            groupBoxChart_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_OAS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartDiag_OAS).BeginInit();
            SuspendLayout();
            // openFileDialogTask_OAS
            openFileDialogTask_OAS.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            // groupBoxTask_OAS
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(14, 12);
            groupBoxTask_OAS.Size = new Size(760, 66);
            groupBoxTask_OAS.Text = "Условие";
            // labelTask_OAS
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Padding = new Padding(6, 4, 6, 4);
            labelTask_OAS.Text = "Прочитать данные из файла InPutFileTask5V7.txt. Вывести в DataGridView все числа больше 5 (округление до 3 знаков) и построить диаграмму.";
            // groupBoxGrid_OAS
            groupBoxGrid_OAS.Controls.Add(dataGridViewNums_OAS);
            groupBoxGrid_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxGrid_OAS.Location = new Point(14, 90);
            groupBoxGrid_OAS.Size = new Size(240, 320);
            groupBoxGrid_OAS.Text = "Числа > 5";
            // dataGridViewNums_OAS
            dataGridViewNums_OAS.AllowUserToAddRows = false;
            dataGridViewNums_OAS.AllowUserToDeleteRows = false;
            dataGridViewNums_OAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewNums_OAS.BackgroundColor = Color.White;
            dataGridViewNums_OAS.Columns.AddRange(new DataGridViewColumn[] { colIdx, colVal });
            dataGridViewNums_OAS.Dock = DockStyle.Fill;
            dataGridViewNums_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewNums_OAS.ReadOnly = true;
            dataGridViewNums_OAS.RowHeadersVisible = false;
            colIdx.HeaderText = "№";
            colIdx.Name = "colIdx";
            colVal.HeaderText = "Значение";
            colVal.Name = "colVal";
            // groupBoxChart_OAS
            groupBoxChart_OAS.Controls.Add(chartDiag_OAS);
            groupBoxChart_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxChart_OAS.Location = new Point(268, 90);
            groupBoxChart_OAS.Size = new Size(506, 320);
            groupBoxChart_OAS.Text = "Диаграмма";
            // chartDiag_OAS
            chartArea1.Name = "ChartArea1";
            chartDiag_OAS.ChartAreas.Add(chartArea1);
            chartDiag_OAS.Dock = DockStyle.Fill;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = SeriesChartType.Column;
            series1.Color = Color.DarkOrange;
            series1.IsXValueIndexed = true;
            series1.Name = "Значения";
            chartDiag_OAS.Series.Add(series1);
            // buttonDone_OAS
            buttonDone_OAS.BackColor = Color.DarkOrange;
            buttonDone_OAS.FlatStyle = FlatStyle.Flat;
            buttonDone_OAS.FlatAppearance.BorderSize = 0;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.ForeColor = Color.White;
            buttonDone_OAS.Location = new Point(14, 424);
            buttonDone_OAS.Size = new Size(240, 38);
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // buttonOpenFile_OAS
            buttonOpenFile_OAS.BackColor = Color.FromArgb(70, 130, 180);
            buttonOpenFile_OAS.FlatStyle = FlatStyle.Flat;
            buttonOpenFile_OAS.FlatAppearance.BorderSize = 0;
            buttonOpenFile_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonOpenFile_OAS.ForeColor = Color.White;
            buttonOpenFile_OAS.Location = new Point(268, 424);
            buttonOpenFile_OAS.Size = new Size(240, 38);
            buttonOpenFile_OAS.Text = "Выбрать файл";
            buttonOpenFile_OAS.UseVisualStyleBackColor = false;
            buttonOpenFile_OAS.Click += buttonOpenFile_OAS_Click;
            // buttonHelp_OAS
            buttonHelp_OAS.BackColor = Color.DimGray;
            buttonHelp_OAS.FlatStyle = FlatStyle.Flat;
            buttonHelp_OAS.FlatAppearance.BorderSize = 0;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.ForeColor = Color.White;
            buttonHelp_OAS.Location = new Point(624, 424);
            buttonHelp_OAS.Size = new Size(150, 38);
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(788, 478);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonOpenFile_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxChart_OAS);
            Controls.Add(groupBoxGrid_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Олонцев А. С. | ПИНб-26-1";
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxGrid_OAS.ResumeLayout(false);
            groupBoxChart_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_OAS).EndInit();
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
