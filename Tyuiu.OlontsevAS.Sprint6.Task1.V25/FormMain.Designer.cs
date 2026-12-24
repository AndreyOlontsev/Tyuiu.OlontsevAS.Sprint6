namespace Tyuiu.OlontsevAS.Sprint6.Task1.V25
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
            groupBoxTask_OAS = new GroupBox();
            labelTask_OAS = new Label();
            groupBoxInput_OAS = new GroupBox();
            labelStart_OAS = new Label();
            labelStop_OAS = new Label();
            textBoxStartStep_OAS = new TextBox();
            textBoxStopStep_OAS = new TextBox();
            groupBoxResult_OAS = new GroupBox();
            textBoxResult_OAS = new TextBox();
            buttonDone_OAS = new Button();
            buttonHelp_OAS = new Button();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxInput_OAS.SuspendLayout();
            groupBoxResult_OAS.SuspendLayout();
            SuspendLayout();
            // groupBoxTask_OAS
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(14, 12);
            groupBoxTask_OAS.Size = new Size(552, 82);
            groupBoxTask_OAS.Text = "Условие";
            // labelTask_OAS
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Padding = new Padding(6, 4, 6, 4);
            labelTask_OAS.Text = "Табулировать функцию F(x) = (5x + 2,5) / (sin(x) - 2) + 2 на диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть 0. Округлить до двух знаков после запятой.";
            // groupBoxInput_OAS
            groupBoxInput_OAS.Controls.Add(labelStart_OAS);
            groupBoxInput_OAS.Controls.Add(labelStop_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStartStep_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStopStep_OAS);
            groupBoxInput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxInput_OAS.Location = new Point(14, 106);
            groupBoxInput_OAS.Size = new Size(216, 124);
            groupBoxInput_OAS.Text = "Ввод данных";
            // labelStart_OAS
            labelStart_OAS.AutoSize = true;
            labelStart_OAS.Font = new Font("Segoe UI", 9F);
            labelStart_OAS.Location = new Point(14, 34);
            labelStart_OAS.Text = "Начало шага:";
            // textBoxStartStep_OAS
            textBoxStartStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStartStep_OAS.Location = new Point(118, 30);
            textBoxStartStep_OAS.Size = new Size(80, 24);
            textBoxStartStep_OAS.Text = "-5";
            // labelStop_OAS
            labelStop_OAS.AutoSize = true;
            labelStop_OAS.Font = new Font("Segoe UI", 9F);
            labelStop_OAS.Location = new Point(14, 74);
            labelStop_OAS.Text = "Конец шага:";
            // textBoxStopStep_OAS
            textBoxStopStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStopStep_OAS.Location = new Point(118, 70);
            textBoxStopStep_OAS.Size = new Size(80, 24);
            textBoxStopStep_OAS.Text = "5";
            // buttonDone_OAS
            buttonDone_OAS.BackColor = Color.DarkOrange;
            buttonDone_OAS.FlatStyle = FlatStyle.Flat;
            buttonDone_OAS.FlatAppearance.BorderSize = 0;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.ForeColor = Color.White;
            buttonDone_OAS.Location = new Point(14, 244);
            buttonDone_OAS.Size = new Size(216, 40);
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // buttonHelp_OAS
            buttonHelp_OAS.BackColor = Color.DimGray;
            buttonHelp_OAS.FlatStyle = FlatStyle.Flat;
            buttonHelp_OAS.FlatAppearance.BorderSize = 0;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.ForeColor = Color.White;
            buttonHelp_OAS.Location = new Point(14, 294);
            buttonHelp_OAS.Size = new Size(216, 36);
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // groupBoxResult_OAS
            groupBoxResult_OAS.Controls.Add(textBoxResult_OAS);
            groupBoxResult_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxResult_OAS.Location = new Point(242, 106);
            groupBoxResult_OAS.Size = new Size(324, 250);
            groupBoxResult_OAS.Text = "Результат";
            // textBoxResult_OAS
            textBoxResult_OAS.BackColor = Color.White;
            textBoxResult_OAS.Dock = DockStyle.Fill;
            textBoxResult_OAS.Font = new Font("Consolas", 9.5F);
            textBoxResult_OAS.Multiline = true;
            textBoxResult_OAS.ReadOnly = true;
            textBoxResult_OAS.ScrollBars = ScrollBars.Vertical;
            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(580, 372);
            Controls.Add(groupBoxResult_OAS);
            Controls.Add(buttonHelp_OAS);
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
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_OAS;
        private Label labelTask_OAS;
        private GroupBox groupBoxInput_OAS;
        private Label labelStart_OAS;
        private Label labelStop_OAS;
        private TextBox textBoxStartStep_OAS;
        private TextBox textBoxStopStep_OAS;
        private GroupBox groupBoxResult_OAS;
        private TextBox textBoxResult_OAS;
        private Button buttonDone_OAS;
        private Button buttonHelp_OAS;
    }
}
