namespace Tyuiu.OlontsevAS.Sprint6.Task6.V12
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
            groupBoxIn_OAS = new GroupBox();
            textBoxIn_OAS = new TextBox();
            groupBoxOut_OAS = new GroupBox();
            textBoxOut_OAS = new TextBox();
            buttonOpenFile_OAS = new Button();
            buttonDone_OAS = new Button();
            buttonHelp_OAS = new Button();
            openFileDialogTask_OAS = new OpenFileDialog();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxIn_OAS.SuspendLayout();
            groupBoxOut_OAS.SuspendLayout();
            SuspendLayout();
            // openFileDialogTask_OAS
            openFileDialogTask_OAS.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            // groupBoxTask_OAS
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(14, 12);
            groupBoxTask_OAS.Size = new Size(672, 66);
            groupBoxTask_OAS.Text = "Условие";
            // labelTask_OAS
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Padding = new Padding(6, 4, 6, 4);
            labelTask_OAS.Text = "Дан файл InPutFileTask6V12.txt. Загрузить файл в textBoxIn через openFileDialog. Вывести слова, содержащие букву 'w', в textBoxOut.";
            // groupBoxIn_OAS
            groupBoxIn_OAS.Controls.Add(textBoxIn_OAS);
            groupBoxIn_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxIn_OAS.Location = new Point(14, 90);
            groupBoxIn_OAS.Size = new Size(328, 250);
            groupBoxIn_OAS.Text = "Входной текст";
            // textBoxIn_OAS
            textBoxIn_OAS.BackColor = Color.White;
            textBoxIn_OAS.Dock = DockStyle.Fill;
            textBoxIn_OAS.Font = new Font("Segoe UI", 9F);
            textBoxIn_OAS.Multiline = true;
            textBoxIn_OAS.ReadOnly = true;
            textBoxIn_OAS.ScrollBars = ScrollBars.Vertical;
            // groupBoxOut_OAS
            groupBoxOut_OAS.Controls.Add(textBoxOut_OAS);
            groupBoxOut_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOut_OAS.Location = new Point(358, 90);
            groupBoxOut_OAS.Size = new Size(328, 250);
            groupBoxOut_OAS.Text = "Результат (слова с 'w')";
            // textBoxOut_OAS
            textBoxOut_OAS.BackColor = Color.White;
            textBoxOut_OAS.Dock = DockStyle.Fill;
            textBoxOut_OAS.Font = new Font("Segoe UI", 9F);
            textBoxOut_OAS.Multiline = true;
            textBoxOut_OAS.ReadOnly = true;
            textBoxOut_OAS.ScrollBars = ScrollBars.Vertical;
            // buttonOpenFile_OAS
            buttonOpenFile_OAS.BackColor = Color.FromArgb(70, 130, 180);
            buttonOpenFile_OAS.FlatStyle = FlatStyle.Flat;
            buttonOpenFile_OAS.FlatAppearance.BorderSize = 0;
            buttonOpenFile_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonOpenFile_OAS.ForeColor = Color.White;
            buttonOpenFile_OAS.Location = new Point(14, 354);
            buttonOpenFile_OAS.Size = new Size(210, 38);
            buttonOpenFile_OAS.Text = "Открыть файл";
            buttonOpenFile_OAS.UseVisualStyleBackColor = false;
            buttonOpenFile_OAS.Click += buttonOpenFile_OAS_Click;
            // buttonDone_OAS
            buttonDone_OAS.BackColor = Color.DarkOrange;
            buttonDone_OAS.Enabled = false;
            buttonDone_OAS.FlatStyle = FlatStyle.Flat;
            buttonDone_OAS.FlatAppearance.BorderSize = 0;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.ForeColor = Color.White;
            buttonDone_OAS.Location = new Point(236, 354);
            buttonDone_OAS.Size = new Size(210, 38);
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // buttonHelp_OAS
            buttonHelp_OAS.BackColor = Color.DimGray;
            buttonHelp_OAS.FlatStyle = FlatStyle.Flat;
            buttonHelp_OAS.FlatAppearance.BorderSize = 0;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.ForeColor = Color.White;
            buttonHelp_OAS.Location = new Point(536, 354);
            buttonHelp_OAS.Size = new Size(150, 38);
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(700, 408);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(buttonOpenFile_OAS);
            Controls.Add(groupBoxOut_OAS);
            Controls.Add(groupBoxIn_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Олонцев А. С. | ПИНб-26-1";
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxIn_OAS.ResumeLayout(false);
            groupBoxIn_OAS.PerformLayout();
            groupBoxOut_OAS.ResumeLayout(false);
            groupBoxOut_OAS.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_OAS;
        private Label labelTask_OAS;
        private GroupBox groupBoxIn_OAS;
        private TextBox textBoxIn_OAS;
        private GroupBox groupBoxOut_OAS;
        private TextBox textBoxOut_OAS;
        private Button buttonOpenFile_OAS;
        private Button buttonDone_OAS;
        private Button buttonHelp_OAS;
        private OpenFileDialog openFileDialogTask_OAS;
    }
}
