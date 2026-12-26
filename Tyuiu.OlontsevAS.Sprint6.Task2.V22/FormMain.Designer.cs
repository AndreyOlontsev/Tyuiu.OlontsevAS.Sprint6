namespace Tyuiu.OlontsevAS.Sprint6.Task2.V22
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
            groupBoxOutput_OAS = new GroupBox();
            dataGridViewFunction_OAS = new DataGridView();
            colX = new DataGridViewTextBoxColumn();
            colY = new DataGridViewTextBoxColumn();
            buttonDone_OAS = new Button();
            buttonHelp_OAS = new Button();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxInput_OAS.SuspendLayout();
            groupBoxOutput_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_OAS).BeginInit();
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
            groupBoxTask_OAS.Size = new Size(554, 321);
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
            labelTask_OAS.Size = new Size(548, 291);
            labelTask_OAS.TabIndex = 0;
            labelTask_OAS.Text = "Табулировать функцию F(x) = (2x - 3) / (cos(x) + x) + 5 на диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть 0. Вывести значения в DataGridView, округлить до двух знаков.";
            labelTask_OAS.Click += labelTask_OAS_Click;
            // 
            // groupBoxInput_OAS
            // 
            groupBoxInput_OAS.Controls.Add(labelStart_OAS);
            groupBoxInput_OAS.Controls.Add(labelStop_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStartStep_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxStopStep_OAS);
            groupBoxInput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxInput_OAS.Location = new Point(19, 388);
            groupBoxInput_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxInput_OAS.Name = "groupBoxInput_OAS";
            groupBoxInput_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxInput_OAS.Size = new Size(325, 91);
            groupBoxInput_OAS.TabIndex = 3;
            groupBoxInput_OAS.TabStop = false;
            groupBoxInput_OAS.Text = "Ввод данных";
            // 
            // labelStart_OAS
            // 
            labelStart_OAS.AutoSize = true;
            labelStart_OAS.Font = new Font("Segoe UI", 9F);
            labelStart_OAS.Location = new Point(16, 26);
            labelStart_OAS.Name = "labelStart_OAS";
            labelStart_OAS.Size = new Size(88, 20);
            labelStart_OAS.TabIndex = 0;
            labelStart_OAS.Text = "Старт шага:";
            // 
            // labelStop_OAS
            // 
            labelStop_OAS.AutoSize = true;
            labelStop_OAS.Font = new Font("Segoe UI", 9F);
            labelStop_OAS.Location = new Point(195, 26);
            labelStop_OAS.Name = "labelStop_OAS";
            labelStop_OAS.Size = new Size(94, 20);
            labelStop_OAS.TabIndex = 1;
            labelStop_OAS.Text = "Конец шага:";
            // 
            // textBoxStartStep_OAS
            // 
            textBoxStartStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStartStep_OAS.Location = new Point(16, 54);
            textBoxStartStep_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxStartStep_OAS.Name = "textBoxStartStep_OAS";
            textBoxStartStep_OAS.Size = new Size(91, 29);
            textBoxStartStep_OAS.TabIndex = 2;
            textBoxStartStep_OAS.Text = "-5";
            // 
            // textBoxStopStep_OAS
            // 
            textBoxStopStep_OAS.Font = new Font("Segoe UI", 9.5F);
            textBoxStopStep_OAS.Location = new Point(195, 56);
            textBoxStopStep_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxStopStep_OAS.Name = "textBoxStopStep_OAS";
            textBoxStopStep_OAS.Size = new Size(91, 29);
            textBoxStopStep_OAS.TabIndex = 3;
            textBoxStopStep_OAS.Text = "5";
            // 
            // groupBoxOutput_OAS
            // 
            groupBoxOutput_OAS.Controls.Add(dataGridViewFunction_OAS);
            groupBoxOutput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOutput_OAS.Location = new Point(596, 32);
            groupBoxOutput_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxOutput_OAS.Name = "groupBoxOutput_OAS";
            groupBoxOutput_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxOutput_OAS.Size = new Size(136, 429);
            groupBoxOutput_OAS.TabIndex = 0;
            groupBoxOutput_OAS.TabStop = false;
            groupBoxOutput_OAS.Text = "Таблица значений";
            // 
            // dataGridViewFunction_OAS
            // 
            dataGridViewFunction_OAS.AllowUserToAddRows = false;
            dataGridViewFunction_OAS.AllowUserToDeleteRows = false;
            dataGridViewFunction_OAS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFunction_OAS.BackgroundColor = Color.White;
            dataGridViewFunction_OAS.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_OAS.Columns.AddRange(new DataGridViewColumn[] { colX, colY });
            dataGridViewFunction_OAS.Dock = DockStyle.Fill;
            dataGridViewFunction_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewFunction_OAS.Location = new Point(3, 26);
            dataGridViewFunction_OAS.Margin = new Padding(3, 4, 3, 4);
            dataGridViewFunction_OAS.Name = "dataGridViewFunction_OAS";
            dataGridViewFunction_OAS.ReadOnly = true;
            dataGridViewFunction_OAS.RowHeadersVisible = false;
            dataGridViewFunction_OAS.RowHeadersWidth = 51;
            dataGridViewFunction_OAS.Size = new Size(130, 399);
            dataGridViewFunction_OAS.TabIndex = 0;
            // 
            // colX
            // 
            colX.HeaderText = "X";
            colX.MinimumWidth = 6;
            colX.Name = "colX";
            colX.ReadOnly = true;
            // 
            // colY
            // 
            colY.HeaderText = "f(x)";
            colY.MinimumWidth = 6;
            colY.Name = "colY";
            colY.ReadOnly = true;
            // 
            // buttonDone_OAS
            // 
            buttonDone_OAS.BackColor = Color.Lime;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.Location = new Point(462, 388);
            buttonDone_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(108, 92);
            buttonDone_OAS.TabIndex = 2;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            buttonDone_OAS.MouseDown += buttonDone_OAS_MouseDown;
            buttonDone_OAS.MouseEnter += buttonDone_OAS_Click;
            buttonDone_OAS.MouseLeave += buttonDone_OAS_Click;
            // 
            // buttonHelp_OAS
            // 
            buttonHelp_OAS.BackColor = SystemColors.MenuHighlight;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.Location = new Point(350, 388);
            buttonHelp_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(106, 92);
            buttonHelp_OAS.TabIndex = 1;
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1092, 509);
            Controls.Add(groupBoxOutput_OAS);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxInput_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 2  | Вариант 22 | Олонцев А.С.";
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxInput_OAS.ResumeLayout(false);
            groupBoxInput_OAS.PerformLayout();
            groupBoxOutput_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_OAS).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_OAS;
        private Label labelTask_OAS;
        private GroupBox groupBoxInput_OAS;
        private Label labelStart_OAS;
        private Label labelStop_OAS;
        private TextBox textBoxStartStep_OAS;
        private TextBox textBoxStopStep_OAS;
        private GroupBox groupBoxOutput_OAS;
        private DataGridView dataGridViewFunction_OAS;
        private DataGridViewTextBoxColumn colX;
        private DataGridViewTextBoxColumn colY;
        private Button buttonDone_OAS;
        private Button buttonHelp_OAS;
    }
}