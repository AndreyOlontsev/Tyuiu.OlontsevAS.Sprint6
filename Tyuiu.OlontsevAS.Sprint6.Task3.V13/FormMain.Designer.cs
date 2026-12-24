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
            groupBoxOut_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_OAS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_OAS).BeginInit();
            SuspendLayout();
            // groupBoxTask_OAS
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.Location = new Point(14, 12);
            groupBoxTask_OAS.Size = new Size(572, 68);
            groupBoxTask_OAS.Text = "Условие";
            // labelTask_OAS
            labelTask_OAS.Dock = DockStyle.Fill;
            labelTask_OAS.Font = new Font("Segoe UI", 9F);
            labelTask_OAS.Padding = new Padding(6, 4, 6, 4);
            labelTask_OAS.Text = "Дан массив 5 на 5 элементов. Выполнить сортировку по возрастанию во втором столбце. Результат вывести в DataGridView.";
            // groupBoxIn_OAS
            groupBoxIn_OAS.Controls.Add(dataGridViewMatrix_OAS);
            groupBoxIn_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxIn_OAS.Location = new Point(14, 92);
            groupBoxIn_OAS.Size = new Size(278, 190);
            groupBoxIn_OAS.Text = "Исходная матрица";
            // dataGridViewMatrix_OAS
            dataGridViewMatrix_OAS.AllowUserToAddRows = false;
            dataGridViewMatrix_OAS.AllowUserToDeleteRows = false;
            dataGridViewMatrix_OAS.BackgroundColor = Color.White;
            dataGridViewMatrix_OAS.ColumnHeadersVisible = false;
            dataGridViewMatrix_OAS.Dock = DockStyle.Fill;
            dataGridViewMatrix_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewMatrix_OAS.ReadOnly = true;
            dataGridViewMatrix_OAS.RowHeadersVisible = false;
            // groupBoxOut_OAS
            groupBoxOut_OAS.Controls.Add(dataGridViewResult_OAS);
            groupBoxOut_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOut_OAS.Location = new Point(308, 92);
            groupBoxOut_OAS.Size = new Size(278, 190);
            groupBoxOut_OAS.Text = "Результат";
            // dataGridViewResult_OAS
            dataGridViewResult_OAS.AllowUserToAddRows = false;
            dataGridViewResult_OAS.AllowUserToDeleteRows = false;
            dataGridViewResult_OAS.BackgroundColor = Color.White;
            dataGridViewResult_OAS.ColumnHeadersVisible = false;
            dataGridViewResult_OAS.Dock = DockStyle.Fill;
            dataGridViewResult_OAS.Font = new Font("Segoe UI", 9F);
            dataGridViewResult_OAS.ReadOnly = true;
            dataGridViewResult_OAS.RowHeadersVisible = false;
            // buttonDone_OAS
            buttonDone_OAS.BackColor = Color.DarkOrange;
            buttonDone_OAS.FlatStyle = FlatStyle.Flat;
            buttonDone_OAS.FlatAppearance.BorderSize = 0;
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.ForeColor = Color.White;
            buttonDone_OAS.Location = new Point(14, 296);
            buttonDone_OAS.Size = new Size(430, 38);
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = false;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // buttonHelp_OAS
            buttonHelp_OAS.BackColor = Color.DimGray;
            buttonHelp_OAS.FlatStyle = FlatStyle.Flat;
            buttonHelp_OAS.FlatAppearance.BorderSize = 0;
            buttonHelp_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonHelp_OAS.ForeColor = Color.White;
            buttonHelp_OAS.Location = new Point(456, 296);
            buttonHelp_OAS.Size = new Size(130, 38);
            buttonHelp_OAS.Text = "Справка";
            buttonHelp_OAS.UseVisualStyleBackColor = false;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // FormMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(600, 350);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxOut_OAS);
            Controls.Add(groupBoxIn_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Выполнил: Олонцев А. С. | ПИНб-26-1";
            Load += FormMain_Load;
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxIn_OAS.ResumeLayout(false);
            groupBoxOut_OAS.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_OAS).EndInit();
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
