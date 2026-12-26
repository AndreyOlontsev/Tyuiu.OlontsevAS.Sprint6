namespace Tyuiu.OlontsevAS.Sprint6.Task3.V13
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
            dataGridViewMatrix_OAS = new DataGridView();
            groupBoxOut_OAS = new GroupBox();
            dataGridViewResult_OAS = new DataGridView();
            buttonDone_OAS = new Button();
            buttonHelp_OAS = new Button();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxIn_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_OAS).BeginInit();
            groupBoxOut_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_OAS).BeginInit();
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
            groupBoxTask_OAS.Size = new Size(654, 91);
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
            labelTask_OAS.Size = new Size(648, 61);
            labelTask_OAS.TabIndex = 0;
            labelTask_OAS.Text = "Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию во втором столбце. Результат вывести в DataGridView.";
            labelTask_OAS.Click += labelTask_OAS_Click;
            // 
            // groupBoxIn_OAS
            // 
            groupBoxIn_OAS.Controls.Add(dataGridViewMatrix_OAS);
            groupBoxIn_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxIn_OAS.Location = new Point(16, 123);
            groupBoxIn_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxIn_OAS.Name = "groupBoxIn_OAS";
            groupBoxIn_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxIn_OAS.Size = new Size(318, 253);
            groupBoxIn_OAS.TabIndex = 3;
            groupBoxIn_OAS.TabStop = false;
            groupBoxIn_OAS.Text = "Исходная матрица";
            // 
            // dataGridViewMatrix_OAS
            // 
            dataGridViewMatrix_OAS.AllowUserToAddRows = false;
            dataGridViewMatrix_OAS.AllowUserToDeleteRows = false;
            dataGridViewMatrix_OAS.BackgroundColor = Color.White;
            dataGridViewMatrix_OAS.ColumnHeadersHeight = 29;
            dataGridViewMatrix_OAS.ColumnHeadersVisible = false;
            dataGridViewMatrix_OAS.Cursor = Cursors.IBeam;
            dataGridViewMatrix_OAS.Dock = DockStyle.Fill;
            dataGridViewMatrix_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewMatrix_OAS.Location = new Point(3, 26);
            dataGridViewMatrix_OAS.Margin = new Padding(3, 4, 3, 4);
            dataGridViewMatrix_OAS.Name = "dataGridViewMatrix_OAS";
            dataGridViewMatrix_OAS.ReadOnly = true;
            dataGridViewMatrix_OAS.RowHeadersVisible = false;
            dataGridViewMatrix_OAS.RowHeadersWidth = 51;
            dataGridViewMatrix_OAS.Size = new Size(312, 223);
            dataGridViewMatrix_OAS.TabIndex = 0;
            // 
            // groupBoxOut_OAS
            // 
            groupBoxOut_OAS.Controls.Add(dataGridViewResult_OAS);
            groupBoxOut_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOut_OAS.Location = new Point(352, 123);
            groupBoxOut_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxOut_OAS.Name = "groupBoxOut_OAS";
            groupBoxOut_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxOut_OAS.Size = new Size(318, 253);
            groupBoxOut_OAS.TabIndex = 2;
            groupBoxOut_OAS.TabStop = false;
            groupBoxOut_OAS.Text = "Результат";
            // 
            // dataGridViewResult_OAS
            // 
            dataGridViewResult_OAS.AllowUserToAddRows = false;
            dataGridViewResult_OAS.AllowUserToDeleteRows = false;
            dataGridViewResult_OAS.BackgroundColor = Color.White;
            dataGridViewResult_OAS.ColumnHeadersHeight = 29;
            dataGridViewResult_OAS.ColumnHeadersVisible = false;
            dataGridViewResult_OAS.Cursor = Cursors.IBeam;
            dataGridViewResult_OAS.Dock = DockStyle.Fill;
            dataGridViewResult_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewResult_OAS.Location = new Point(3, 26);
            dataGridViewResult_OAS.Margin = new Padding(3, 4, 3, 4);
            dataGridViewResult_OAS.Name = "dataGridViewResult_OAS";
            dataGridViewResult_OAS.ReadOnly = true;
            dataGridViewResult_OAS.RowHeadersVisible = false;
            dataGridViewResult_OAS.RowHeadersWidth = 51;
            dataGridViewResult_OAS.Size = new Size(312, 223);
            dataGridViewResult_OAS.TabIndex = 0;
            dataGridViewResult_OAS.CellContentClick += dataGridViewResult_OAS_CellContentClick;
            // 
            // buttonDone_OAS
            // 
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.Location = new Point(16, 395);
            buttonDone_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(580, 51);
            buttonDone_OAS.TabIndex = 1;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = true;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // 
            // buttonHelp_OAS
            // 
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.Location = new Point(602, 395);
            buttonHelp_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(68, 51);
            buttonHelp_OAS.TabIndex = 0;
            buttonHelp_OAS.Text = "?";
            buttonHelp_OAS.UseVisualStyleBackColor = true;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(686, 467);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxOut_OAS);
            Controls.Add(groupBoxIn_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3  | Вариант 13 | Олонцев А.С.";
            Load += FormMain_Load;
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxIn_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_OAS).EndInit();
            groupBoxOut_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_OAS).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxTask_OAS;
        private Label labelTask_OAS;
        private GroupBox groupBoxIn_OAS;
        private DataGridView dataGridViewMatrix_OAS;
        private GroupBox groupBoxOut_OAS;
        private DataGridView dataGridViewResult_OAS;
        private Button buttonDone_OAS;
        private Button buttonHelp_OAS;
    }
}
