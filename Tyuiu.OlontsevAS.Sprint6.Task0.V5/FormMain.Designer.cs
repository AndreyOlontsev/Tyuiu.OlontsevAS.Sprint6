namespace Tyuiu.OlontsevAS.Sprint6.Task0.V5
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxTask_OAS = new GroupBox();
            labelTask_OAS = new Label();
            groupBoxInput_OAS = new GroupBox();
            labelVarX_OAS = new Label();
            textBoxVarX_OAS = new TextBox();
            groupBoxOutput_OAS = new GroupBox();
            textBoxResult_OAS = new TextBox();
            buttonDone_OAS = new Button();
            buttonHelp_OAS = new Button();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxInput_OAS.SuspendLayout();
            groupBoxOutput_OAS.SuspendLayout();
            SuspendLayout();
            // groupBoxTask_OAS
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.ForeColor = Color.FromArgb(45, 45, 48);
            groupBoxTask_OAS.Location = new Point(16, 14);
            groupBoxTask_OAS.Name = "groupBoxTask_OAS";
            groupBoxTask_OAS.Size = new Size(468, 92);
            groupBoxTask_OAS.TabIndex = 0;
            groupBoxTask_OAS.TabStop = false;
            groupBoxTask_OAS.Text = "Условие";
            // labelTask_OAS
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Location = new Point(3, 21);
            labelTask_OAS.Name = "labelTask_OAS";
            labelTask_OAS.Padding = new Padding(6, 4, 6, 4);
            labelTask_OAS.Size = new Size(462, 68);
            labelTask_OAS.Text = "Дано выражение F(x) = -1,4x³ + 2,3x² + 0,6x. Вычислить его значение при x = 5, результат вывести в TextBox. Округлить до трёх знаков после запятой.";
            // groupBoxInput_OAS
            groupBoxInput_OAS.Controls.Add(labelVarX_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxVarX_OAS);
            groupBoxInput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxInput_OAS.ForeColor = Color.FromArgb(45, 45, 48);
            groupBoxInput_OAS.Location = new Point(16, 118);
            groupBoxInput_OAS.Name = "groupBoxInput_OAS";
            groupBoxInput_OAS.Size = new Size(220, 96);
            groupBoxInput_OAS.TabIndex = 1;
            groupBoxInput_OAS.TabStop = false;
            groupBoxInput_OAS.Text = "Ввод данных";
            // labelVarX_OAS
            labelVarX_OAS.AutoSize = true;
            labelVarX_OAS.Font = new Font("Segoe UI", 9F);
            labelVarX_OAS.Location = new Point(14, 38);
            labelVarX_OAS.Name = "labelVarX_OAS";
            labelVarX_OAS.Text = "Значение X:";
            // textBoxVarX_OAS
            textBoxVarX_OAS.BackColor = Color.White;
            textBoxVarX_OAS.Font = new Font("Segoe UI", 10F);
            textBoxVarX_OAS.Location = new Point(108, 34);
            textBoxVarX_OAS.Name = "textBoxVarX_OAS";
            textBoxVarX_OAS.Size = new Size(92, 25);
            textBoxVarX_OAS.TabIndex = 0;
            textBoxVarX_OAS.Text = "5";
            textBoxVarX_OAS.KeyPress += textBoxVarX_OAS_KeyPress;
            // groupBoxOutput_OAS
            groupBoxOutput_OAS.Controls.Add(textBoxResult_OAS);
            groupBoxOutput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOutput_OAS.ForeColor = Color.FromArgb(45, 45, 48);
            groupBoxOutput_OAS.Location = new Point(252, 118);
            groupBoxOutput_OAS.Name = "groupBoxOutput_OAS";
            groupBoxOutput_OAS.Size = new Size(232, 96);
            groupBoxOutput_OAS.TabIndex = 2;
            groupBoxOutput_OAS.TabStop = false;
            groupBoxOutput_OAS.Text = "Результат";
            // textBoxResult_OAS
            textBoxResult_OAS.BackColor = Color.White;
            textBoxResult_OAS.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            textBoxResult_OAS.Location = new Point(16, 34);
            textBoxResult_OAS.Name = "textBoxResult_OAS";
            textBoxResult_OAS.ReadOnly = true;
            textBoxResult_OAS.Size = new Size(198, 27);
            textBoxResult_OAS.TabIndex = 0;
            textBoxResult_OAS.TextAlign = HorizontalAlignment.Center;
            // buttonDone_OAS
            buttonDone_OAS.BackColor = Color.DarkOrange;
            buttonDone_OAS.FlatStyle = FlatStyle.Flat;
            buttonDone_OAS.FlatAppearance.BorderSize = 0;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.ForeColor = Color.White;
            buttonDone_OAS.Location = new Point(16, 228);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(340, 38);
            buttonDone_OAS.TabIndex = 3;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // buttonHelp_OAS
            buttonHelp_OAS.BackColor = Color.DimGray;
            buttonHelp_OAS.FlatStyle = FlatStyle.Flat;
            buttonHelp_OAS.FlatAppearance.BorderSize = 0;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.ForeColor = Color.White;
            buttonHelp_OAS.Location = new Point(368, 228);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(116, 38);
            buttonHelp_OAS.TabIndex = 4;
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(500, 282);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxOutput_OAS);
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
            groupBoxOutput_OAS.ResumeLayout(false);
            groupBoxOutput_OAS.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_OAS;
        private Label labelTask_OAS;
        private GroupBox groupBoxInput_OAS;
        private Label labelVarX_OAS;
        private TextBox textBoxVarX_OAS;
        private GroupBox groupBoxOutput_OAS;
        private TextBox textBoxResult_OAS;
        private Button buttonDone_OAS;
        private Button buttonHelp_OAS;
    }
}
