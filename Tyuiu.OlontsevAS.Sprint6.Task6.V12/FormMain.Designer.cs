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
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxIn_OAS.SuspendLayout();
            groupBoxOut_OAS.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_OAS
            // 
            groupBoxTask_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(14, 16);
            groupBoxTask_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Name = "groupBoxTask_OAS";
            groupBoxTask_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Size = new Size(936, 88);
            groupBoxTask_OAS.TabIndex = 5;
            groupBoxTask_OAS.TabStop = false;
            groupBoxTask_OAS.Text = "Условие";
            groupBoxTask_OAS.Enter += groupBoxTask_OAS_Enter;
            // 
            // labelTask_OAS
            // 
            labelTask_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Location = new Point(3, 26);
            labelTask_OAS.Name = "labelTask_OAS";
            labelTask_OAS.Padding = new Padding(7, 5, 7, 5);
            labelTask_OAS.Size = new Size(759, 57);
            labelTask_OAS.TabIndex = 0;
            labelTask_OAS.Text = "Дан файл InPutFileTask6V12.txt. Загрузить файл в textBoxIn через openFileDialog. Вывести слова, содержащие букву 'w', в textBoxOut.";
            // 
            // groupBoxIn_OAS
            // 
            groupBoxIn_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxIn_OAS.Controls.Add(textBoxIn_OAS);
            groupBoxIn_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxIn_OAS.Location = new Point(16, 120);
            groupBoxIn_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxIn_OAS.Name = "groupBoxIn_OAS";
            groupBoxIn_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxIn_OAS.Size = new Size(555, 613);
            groupBoxIn_OAS.TabIndex = 4;
            groupBoxIn_OAS.TabStop = false;
            groupBoxIn_OAS.Text = "Входной текст";
            // 
            // textBoxIn_OAS
            // 
            textBoxIn_OAS.BackColor = Color.White;
            textBoxIn_OAS.Dock = DockStyle.Fill;
            textBoxIn_OAS.Font = new Font("Segoe UI", 9F);
            textBoxIn_OAS.Location = new Point(3, 26);
            textBoxIn_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxIn_OAS.Multiline = true;
            textBoxIn_OAS.Name = "textBoxIn_OAS";
            textBoxIn_OAS.ReadOnly = true;
            textBoxIn_OAS.ScrollBars = ScrollBars.Vertical;
            textBoxIn_OAS.Size = new Size(549, 583);
            textBoxIn_OAS.TabIndex = 0;
            // 
            // groupBoxOut_OAS
            // 
            groupBoxOut_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOut_OAS.Controls.Add(textBoxOut_OAS);
            groupBoxOut_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOut_OAS.Location = new Point(409, 120);
            groupBoxOut_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxOut_OAS.Name = "groupBoxOut_OAS";
            groupBoxOut_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxOut_OAS.Size = new Size(555, 613);
            groupBoxOut_OAS.TabIndex = 3;
            groupBoxOut_OAS.TabStop = false;
            groupBoxOut_OAS.Text = "Результат (слова с 'w')";
            // 
            // textBoxOut_OAS
            // 
            textBoxOut_OAS.BackColor = Color.White;
            textBoxOut_OAS.Dock = DockStyle.Fill;
            textBoxOut_OAS.Font = new Font("Segoe UI", 9F);
            textBoxOut_OAS.Location = new Point(3, 26);
            textBoxOut_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxOut_OAS.Multiline = true;
            textBoxOut_OAS.Name = "textBoxOut_OAS";
            textBoxOut_OAS.ReadOnly = true;
            textBoxOut_OAS.ScrollBars = ScrollBars.Vertical;
            textBoxOut_OAS.Size = new Size(549, 583);
            textBoxOut_OAS.TabIndex = 0;
            textBoxOut_OAS.TextChanged += textBoxOut_OAS_TextChanged;
            // 
            // buttonOpenFile_OAS
            // 
            buttonOpenFile_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonOpenFile_OAS.AutoSize = true;
            buttonOpenFile_OAS.BackColor = SystemColors.AppWorkspace;
            buttonOpenFile_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonOpenFile_OAS.Location = new Point(3, 13);
            buttonOpenFile_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonOpenFile_OAS.Name = "buttonOpenFile_OAS";
            buttonOpenFile_OAS.Size = new Size(304, 31);
            buttonOpenFile_OAS.TabIndex = 2;
            buttonOpenFile_OAS.Text = "Открыть файл";
            buttonOpenFile_OAS.UseVisualStyleBackColor = false;
            buttonOpenFile_OAS.Click += buttonOpenFile_OAS_Click;
            // 
            // buttonDone_OAS
            // 
            buttonDone_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonDone_OAS.AutoSize = true;
            buttonDone_OAS.BackColor = SystemColors.ActiveCaption;
            buttonDone_OAS.Enabled = false;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.Location = new Point(313, 13);
            buttonDone_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(328, 31);
            buttonDone_OAS.TabIndex = 1;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // 
            // buttonHelp_OAS
            // 
            buttonHelp_OAS.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonHelp_OAS.AutoSize = true;
            buttonHelp_OAS.BackColor = Color.YellowGreen;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.Location = new Point(647, 13);
            buttonHelp_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(285, 31);
            buttonHelp_OAS.TabIndex = 0;
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // 
            // openFileDialogTask_OAS
            // 
            openFileDialogTask_OAS.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.0825958F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51.9174042F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 290F));
            tableLayoutPanel1.Controls.Add(buttonOpenFile_OAS, 0, 2);
            tableLayoutPanel1.Controls.Add(buttonDone_OAS, 1, 2);
            tableLayoutPanel1.Controls.Add(buttonHelp_OAS, 2, 2);
            tableLayoutPanel1.Location = new Point(12, 736);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 85.91549F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 14.084507F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            tableLayoutPanel1.Size = new Size(935, 64);
            tableLayoutPanel1.TabIndex = 6;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 833);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(groupBoxOut_OAS);
            Controls.Add(groupBoxIn_OAS);
            Controls.Add(groupBoxTask_OAS);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6  | Вариант 12 | Олонцев А.С.";
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxIn_OAS.ResumeLayout(false);
            groupBoxIn_OAS.PerformLayout();
            groupBoxOut_OAS.ResumeLayout(false);
            groupBoxOut_OAS.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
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
        private TableLayoutPanel tableLayoutPanel1;
    }
}
