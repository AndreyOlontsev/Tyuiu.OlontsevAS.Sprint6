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
            labelStop_OAS = new Label();
            textBoxStopStep_OAS = new TextBox();
            labelStart_OAS = new Label();
            textBoxStartStep_OAS = new TextBox();
            buttonDone_OAS = new Button();
            buttonHelp_OAS = new Button();
            groupBoxResult_OAS = new GroupBox();
            textBoxResult_OAS = new RichTextBox();
            labelResalt_OAS = new Label();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxInput_OAS.SuspendLayout();
            groupBoxResult_OAS.SuspendLayout();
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
            groupBoxTask_OAS.Size = new Size(553, 346);
            groupBoxTask_OAS.TabIndex = 4;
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
            labelTask_OAS.Size = new Size(547, 316);
            labelTask_OAS.TabIndex = 0;
            labelTask_OAS.Text = "Табулировать функцию F(x) = (5x + 2,5) / (sin(x) - 2) + 2 на диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть 0. Округлить до двух знаков после запятой.";
            // 
            // groupBoxInput_OAS
            // 
            groupBoxInput_OAS.Controls.Add(labelStop_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStopStep_OAS);
            groupBoxInput_OAS.Controls.Add(labelStart_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStartStep_OAS);
            groupBoxInput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxInput_OAS.Location = new Point(16, 400);
            groupBoxInput_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxInput_OAS.Name = "groupBoxInput_OAS";
            groupBoxInput_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxInput_OAS.Size = new Size(318, 83);
            groupBoxInput_OAS.TabIndex = 3;
            groupBoxInput_OAS.TabStop = false;
            groupBoxInput_OAS.Text = "Ввод данных";
            groupBoxInput_OAS.Enter += groupBoxInput_OAS_Enter;
            // 
            // labelStop_OAS
            // 
            labelStop_OAS.AutoSize = true;
            labelStop_OAS.Font = new Font("Segoe UI", 9F);
            labelStop_OAS.Location = new Point(193, 28);
            labelStop_OAS.Name = "labelStop_OAS";
            labelStop_OAS.Size = new Size(94, 20);
            labelStop_OAS.TabIndex = 1;
            labelStop_OAS.Text = "Конец шага:";
            // 
            // textBoxStopStep_OAS
            // 
            textBoxStopStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStopStep_OAS.Location = new Point(167, 50);
            textBoxStopStep_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxStopStep_OAS.Name = "textBoxStopStep_OAS";
            textBoxStopStep_OAS.Size = new Size(145, 29);
            textBoxStopStep_OAS.TabIndex = 3;
            textBoxStopStep_OAS.Text = "5";
            // 
            // labelStart_OAS
            // 
            labelStart_OAS.AutoSize = true;
            labelStart_OAS.Font = new Font("Segoe UI", 9F);
            labelStart_OAS.Location = new Point(21, 28);
            labelStart_OAS.Name = "labelStart_OAS";
            labelStart_OAS.Size = new Size(102, 20);
            labelStart_OAS.TabIndex = 0;
            labelStart_OAS.Text = "Начало шага:";
            // 
            // textBoxStartStep_OAS
            // 
            textBoxStartStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStartStep_OAS.Location = new Point(6, 50);
            textBoxStartStep_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxStartStep_OAS.Name = "textBoxStartStep_OAS";
            textBoxStartStep_OAS.Size = new Size(139, 29);
            textBoxStartStep_OAS.TabIndex = 2;
            textBoxStartStep_OAS.Text = "-5";
            // 
            // buttonDone_OAS
            // 
            buttonDone_OAS.BackColor = Color.FromArgb(0, 192, 0);
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.Location = new Point(456, 411);
            buttonDone_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(120, 72);
            buttonDone_OAS.TabIndex = 2;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // 
            // buttonHelp_OAS
            // 
            buttonHelp_OAS.BackColor = Color.DodgerBlue;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.Location = new Point(340, 411);
            buttonHelp_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(110, 72);
            buttonHelp_OAS.TabIndex = 1;
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // 
            // groupBoxResult_OAS
            // 
            groupBoxResult_OAS.Controls.Add(textBoxResult_OAS);
            groupBoxResult_OAS.Controls.Add(labelResalt_OAS);
            groupBoxResult_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxResult_OAS.Location = new Point(582, 16);
            groupBoxResult_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxResult_OAS.Name = "groupBoxResult_OAS";
            groupBoxResult_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxResult_OAS.Size = new Size(370, 463);
            groupBoxResult_OAS.TabIndex = 0;
            groupBoxResult_OAS.TabStop = false;
            groupBoxResult_OAS.Text = "Вывод данных";
            groupBoxResult_OAS.Enter += groupBoxResult_OAS_Enter;
            // 
            // textBoxResult_OAS
            // 
            textBoxResult_OAS.Anchor = AnchorStyles.None;
            textBoxResult_OAS.Font = new Font("Consolas", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            textBoxResult_OAS.Location = new Point(11, 49);
            textBoxResult_OAS.Name = "textBoxResult_OAS";
            textBoxResult_OAS.ReadOnly = true;
            textBoxResult_OAS.ScrollBars = RichTextBoxScrollBars.Vertical;
            textBoxResult_OAS.Size = new Size(338, 407);
            textBoxResult_OAS.TabIndex = 1;
            textBoxResult_OAS.Text = "";
            textBoxResult_OAS.TextChanged += textBoxResult_OAS_TextChanged_1;
            // 
            // labelResalt_OAS
            // 
            labelResalt_OAS.AutoSize = true;
            labelResalt_OAS.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelResalt_OAS.Location = new Point(6, 26);
            labelResalt_OAS.Name = "labelResalt_OAS";
            labelResalt_OAS.Size = new Size(75, 20);
            labelResalt_OAS.TabIndex = 0;
            labelResalt_OAS.Text = "Результат";
            labelResalt_OAS.Click += label1_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 496);
            Controls.Add(groupBoxResult_OAS);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxInput_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1  | Вариант 25 | Олонцев А.С.";
            Load += FormMain_Load;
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
        private Button buttonDone_OAS;
        private Button buttonHelp_OAS;
        private GroupBox groupBoxResult_OAS;
        private Label labelResalt_OAS;
        private RichTextBox textBoxResult_OAS;
    }
}
