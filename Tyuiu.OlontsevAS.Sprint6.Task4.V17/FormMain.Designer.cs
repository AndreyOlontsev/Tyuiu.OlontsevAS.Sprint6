using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.OlontsevAS.Sprint6.Task4.V17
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
            groupBoxInput_OAS = new GroupBox();
            labelStart_OAS = new Label();
            labelStop_OAS = new Label();
            textBoxStartStep_OAS = new TextBox();
            textBoxStopStep_OAS = new TextBox();
            buttonDone_OAS = new Button();
            buttonSave_OAS = new Button();
            buttonHelp_OAS = new Button();
            groupBoxResult_OAS = new GroupBox();
            textBoxResult_OAS = new TextBox();
            groupBoxChart_OAS = new GroupBox();
            chartFunction_OAS = new Chart();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxInput_OAS.SuspendLayout();
            groupBoxResult_OAS.SuspendLayout();
            groupBoxChart_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_OAS).BeginInit();
            SuspendLayout();
            // groupBoxTask_OAS
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(14, 12);
            groupBoxTask_OAS.Size = new Size(760, 68);
            groupBoxTask_OAS.Text = "Условие";
            // labelTask_OAS
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Padding = new Padding(6, 4, 6, 4);
            labelTask_OAS.Text = "Табулировать функцию F(x) = sin(x)/(x + 1,7) - cos(x)*4x - 6 на диапазоне [-5; 5] с шагом 1. Вывести в TextBox, построить график и сохранить в OutPutFileTask4V17.txt.";
            // groupBoxInput_OAS
            groupBoxInput_OAS.Controls.Add(labelStart_OAS);
            groupBoxInput_OAS.Controls.Add(labelStop_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStartStep_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStopStep_OAS);
            groupBoxInput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxInput_OAS.Location = new Point(14, 92);
            groupBoxInput_OAS.Size = new Size(210, 108);
            groupBoxInput_OAS.Text = "Диапазон";
            // labelStart_OAS
            labelStart_OAS.AutoSize = true;
            labelStart_OAS.Font = new Font("Segoe UI", 9F);
            labelStart_OAS.Location = new Point(12, 30);
            labelStart_OAS.Text = "Начало:";
            // textBoxStartStep_OAS
            textBoxStartStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStartStep_OAS.Location = new Point(92, 26);
            textBoxStartStep_OAS.Size = new Size(96, 24);
            textBoxStartStep_OAS.Text = "-5";
            // labelStop_OAS
            labelStop_OAS.AutoSize = true;
            labelStop_OAS.Font = new Font("Segoe UI", 9F);
            labelStop_OAS.Location = new Point(12, 66);
            labelStop_OAS.Text = "Конец:";
            // textBoxStopStep_OAS
            textBoxStopStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStopStep_OAS.Location = new Point(92, 62);
            textBoxStopStep_OAS.Size = new Size(96, 24);
            textBoxStopStep_OAS.Text = "5";
            // buttonDone_OAS
            buttonDone_OAS.BackColor = Color.DarkOrange;
            buttonDone_OAS.FlatStyle = FlatStyle.Flat;
            buttonDone_OAS.FlatAppearance.BorderSize = 0;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.ForeColor = Color.White;
            buttonDone_OAS.Location = new Point(14, 212);
            buttonDone_OAS.Size = new Size(210, 36);
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // buttonSave_OAS
            buttonSave_OAS.BackColor = Color.FromArgb(70, 130, 180);
            buttonSave_OAS.FlatStyle = FlatStyle.Flat;
            buttonSave_OAS.FlatAppearance.BorderSize = 0;
            buttonSave_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonSave_OAS.ForeColor = Color.White;
            buttonSave_OAS.Location = new Point(14, 256);
            buttonSave_OAS.Size = new Size(210, 36);
            buttonSave_OAS.Text = "Сохранить";
            buttonSave_OAS.UseVisualStyleBackColor = false;
            buttonSave_OAS.Click += buttonSave_OAS_Click;
            // buttonHelp_OAS
            buttonHelp_OAS.BackColor = Color.DimGray;
            buttonHelp_OAS.FlatStyle = FlatStyle.Flat;
            buttonHelp_OAS.FlatAppearance.BorderSize = 0;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.ForeColor = Color.White;
            buttonHelp_OAS.Location = new Point(14, 300);
            buttonHelp_OAS.Size = new Size(210, 36);
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // groupBoxResult_OAS
            groupBoxResult_OAS.Controls.Add(textBoxResult_OAS);
            groupBoxResult_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxResult_OAS.Location = new Point(14, 348);
            groupBoxResult_OAS.Size = new Size(210, 150);
            groupBoxResult_OAS.Text = "Значения f(x)";
            // textBoxResult_OAS
            textBoxResult_OAS.BackColor = Color.White;
            textBoxResult_OAS.Dock = DockStyle.Fill;
            textBoxResult_OAS.Font = new Font("Consolas", 9.5F);
            textBoxResult_OAS.Multiline = true;
            textBoxResult_OAS.ReadOnly = true;
            textBoxResult_OAS.ScrollBars = ScrollBars.Vertical;
            // groupBoxChart_OAS
            groupBoxChart_OAS.Controls.Add(chartFunction_OAS);
            groupBoxChart_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxChart_OAS.Location = new Point(236, 92);
            groupBoxChart_OAS.Size = new Size(538, 406);
            groupBoxChart_OAS.Text = "График функции";
            // chartFunction_OAS
            chartArea1.AxisX.Title = "Ось X";
            chartArea1.AxisY.Title = "Ось Y";
            chartArea1.Name = "ChartArea1";
            chartFunction_OAS.ChartAreas.Add(chartArea1);
            chartFunction_OAS.Dock = DockStyle.Fill;
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = SeriesChartType.Spline;
            series1.Color = Color.DarkOrange;
            series1.IsXValueIndexed = true;
            series1.Name = "f(x)";
            chartFunction_OAS.Series.Add(series1);
            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(788, 512);
            Controls.Add(groupBoxChart_OAS);
            Controls.Add(groupBoxResult_OAS);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonSave_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxInput_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Олонцев А. С. | ПИНб-26-1";
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxInput_OAS.ResumeLayout(false);
            groupBoxInput_OAS.PerformLayout();
            groupBoxResult_OAS.ResumeLayout(false);
            groupBoxResult_OAS.PerformLayout();
            groupBoxChart_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_OAS).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_OAS;
        private Label labelTask_OAS;
        private GroupBox groupBoxInput_OAS;
        private Label labelStart_OAS;
        private Label labelStop_OAS;
        private TextBox textBoxStartStep_OAS;
        private TextBox textBoxStopStep_OAS;
        private Button buttonDone_OAS;
        private Button buttonSave_OAS;
        private Button buttonHelp_OAS;
        private GroupBox groupBoxResult_OAS;
        private TextBox textBoxResult_OAS;
        private GroupBox groupBoxChart_OAS;
        private Chart chartFunction_OAS;
    }
}
