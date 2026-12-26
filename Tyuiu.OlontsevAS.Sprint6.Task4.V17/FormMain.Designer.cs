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
            groupBoxInput_OAS.SuspendLayout();
            groupBoxResult_OAS.SuspendLayout();
            groupBoxChart_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_OAS).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_OAS
            // 
            groupBoxTask_OAS.BackColor = Color.Silver;
            groupBoxTask_OAS.Dock = DockStyle.Top;
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(0, 0);
            groupBoxTask_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Name = "groupBoxTask_OAS";
            groupBoxTask_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Size = new Size(1013, 129);
            groupBoxTask_OAS.TabIndex = 6;
            groupBoxTask_OAS.TabStop = false;
            groupBoxTask_OAS.Text = "Условие";
            // 
            // labelTask_OAS
            // 
            labelTask_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Location = new Point(6, 34);
            labelTask_OAS.Name = "labelTask_OAS";
            labelTask_OAS.Padding = new Padding(7, 5, 7, 5);
            labelTask_OAS.Size = new Size(1007, 53);
            labelTask_OAS.TabIndex = 0;
            labelTask_OAS.Text = "Табулировать функцию F(x) = sin(x)/(x + 1,7) - cos(x)*4x - 6 на диапазоне [-5; 5] с шагом 1. Вывести в TextBox, построить график и сохранить в OutPutFileTask4V17.txt.";
            labelTask_OAS.Click += labelTask_OAS_Click;
            // 
            // groupBoxInput_OAS
            // 
            groupBoxInput_OAS.BackColor = SystemColors.HighlightText;
            groupBoxInput_OAS.Controls.Add(labelStart_OAS);
            groupBoxInput_OAS.Controls.Add(labelStop_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStartStep_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStopStep_OAS);
            groupBoxInput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxInput_OAS.Location = new Point(12, 149);
            groupBoxInput_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxInput_OAS.Name = "groupBoxInput_OAS";
            groupBoxInput_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxInput_OAS.Size = new Size(240, 144);
            groupBoxInput_OAS.TabIndex = 5;
            groupBoxInput_OAS.TabStop = false;
            groupBoxInput_OAS.Text = "Диапазон";
            // 
            // labelStart_OAS
            // 
            labelStart_OAS.AutoSize = true;
            labelStart_OAS.Font = new Font("Segoe UI", 9F);
            labelStart_OAS.Location = new Point(14, 40);
            labelStart_OAS.Name = "labelStart_OAS";
            labelStart_OAS.Size = new Size(64, 20);
            labelStart_OAS.TabIndex = 0;
            labelStart_OAS.Text = "Начало:";
            // 
            // labelStop_OAS
            // 
            labelStop_OAS.AutoSize = true;
            labelStop_OAS.Font = new Font("Segoe UI", 9F);
            labelStop_OAS.Location = new Point(14, 88);
            labelStop_OAS.Name = "labelStop_OAS";
            labelStop_OAS.Size = new Size(56, 20);
            labelStop_OAS.TabIndex = 1;
            labelStop_OAS.Text = "Конец:";
            // 
            // textBoxStartStep_OAS
            // 
            textBoxStartStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStartStep_OAS.Location = new Point(105, 35);
            textBoxStartStep_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxStartStep_OAS.Name = "textBoxStartStep_OAS";
            textBoxStartStep_OAS.Size = new Size(109, 29);
            textBoxStartStep_OAS.TabIndex = 2;
            textBoxStartStep_OAS.Text = "-5";
            // 
            // textBoxStopStep_OAS
            // 
            textBoxStopStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStopStep_OAS.Location = new Point(105, 83);
            textBoxStopStep_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxStopStep_OAS.Name = "textBoxStopStep_OAS";
            textBoxStopStep_OAS.Size = new Size(109, 29);
            textBoxStopStep_OAS.TabIndex = 3;
            textBoxStopStep_OAS.Text = "5";
            // 
            // buttonDone_OAS
            // 
            buttonDone_OAS.AutoSize = true;
            buttonDone_OAS.BackColor = SystemColors.ActiveCaption;
            buttonDone_OAS.Cursor = Cursors.Hand;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.Location = new Point(16, 306);
            buttonDone_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(240, 48);
            buttonDone_OAS.TabIndex = 4;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // 
            // buttonSave_OAS
            // 
            buttonSave_OAS.AutoSize = true;
            buttonSave_OAS.BackColor = SystemColors.GradientActiveCaption;
            buttonSave_OAS.Cursor = Cursors.Hand;
            buttonSave_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonSave_OAS.Location = new Point(16, 362);
            buttonSave_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonSave_OAS.Name = "buttonSave_OAS";
            buttonSave_OAS.Size = new Size(240, 48);
            buttonSave_OAS.TabIndex = 3;
            buttonSave_OAS.Text = "Сохранить";
            buttonSave_OAS.UseVisualStyleBackColor = false;
            buttonSave_OAS.Click += buttonSave_OAS_Click;
            // 
            // buttonHelp_OAS
            // 
            buttonHelp_OAS.AutoSize = true;
            buttonHelp_OAS.BackColor = SystemColors.GrayText;
            buttonHelp_OAS.Cursor = Cursors.Hand;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.Location = new Point(16, 418);
            buttonHelp_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(240, 48);
            buttonHelp_OAS.TabIndex = 2;
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // 
            // groupBoxResult_OAS
            // 
            groupBoxResult_OAS.AutoSize = true;
            groupBoxResult_OAS.Controls.Add(textBoxResult_OAS);
            groupBoxResult_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxResult_OAS.Location = new Point(16, 474);
            groupBoxResult_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxResult_OAS.Name = "groupBoxResult_OAS";
            groupBoxResult_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxResult_OAS.Size = new Size(240, 200);
            groupBoxResult_OAS.TabIndex = 1;
            groupBoxResult_OAS.TabStop = false;
            groupBoxResult_OAS.Text = "Значения f(x)";
            // 
            // textBoxResult_OAS
            // 
            textBoxResult_OAS.BackColor = Color.White;
            textBoxResult_OAS.Dock = DockStyle.Fill;
            textBoxResult_OAS.Font = new Font("Consolas", 9.5F);
            textBoxResult_OAS.Location = new Point(3, 26);
            textBoxResult_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxResult_OAS.Multiline = true;
            textBoxResult_OAS.Name = "textBoxResult_OAS";
            textBoxResult_OAS.ReadOnly = true;
            textBoxResult_OAS.ScrollBars = ScrollBars.Vertical;
            textBoxResult_OAS.Size = new Size(234, 170);
            textBoxResult_OAS.TabIndex = 0;
            // 
            // groupBoxChart_OAS
            // 
            groupBoxChart_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxChart_OAS.AutoSize = true;
            groupBoxChart_OAS.Controls.Add(chartFunction_OAS);
            groupBoxChart_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxChart_OAS.Location = new Point(270, 149);
            groupBoxChart_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxChart_OAS.Name = "groupBoxChart_OAS";
            groupBoxChart_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxChart_OAS.Size = new Size(718, 515);
            groupBoxChart_OAS.TabIndex = 0;
            groupBoxChart_OAS.TabStop = false;
            groupBoxChart_OAS.Text = "График функции";
            // 
            // chartFunction_OAS
            // 
            chartArea1.AxisX.Title = "Ось X";
            chartArea1.AxisY.Title = "Ось Y";
            chartArea1.Name = "ChartArea1";
            chartFunction_OAS.ChartAreas.Add(chartArea1);
            chartFunction_OAS.Dock = DockStyle.Fill;
            chartFunction_OAS.Location = new Point(3, 26);
            chartFunction_OAS.Margin = new Padding(3, 4, 3, 4);
            chartFunction_OAS.Name = "chartFunction_OAS";
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = SeriesChartType.Spline;
            series1.Color = Color.DarkOrange;
            series1.IsXValueIndexed = true;
            series1.Name = "f(x)";
            chartFunction_OAS.Series.Add(series1);
            chartFunction_OAS.Size = new Size(712, 485);
            chartFunction_OAS.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1013, 584);
            Controls.Add(labelTask_OAS);
            Controls.Add(groupBoxChart_OAS);
            Controls.Add(groupBoxResult_OAS);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonSave_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxInput_OAS);
            Controls.Add(groupBoxTask_OAS);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(800, 450);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4  | Вариант 17 | Олонцев А.С.";
            Load += FormMain_Load;
            groupBoxInput_OAS.ResumeLayout(false);
            groupBoxInput_OAS.PerformLayout();
            groupBoxResult_OAS.ResumeLayout(false);
            groupBoxResult_OAS.PerformLayout();
            groupBoxChart_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_OAS).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
