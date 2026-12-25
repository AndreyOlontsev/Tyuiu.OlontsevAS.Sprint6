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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxTask_OAS = new GroupBox();
            labelTask_OAS = new Label();
            groupBoxInput_OAS = new GroupBox();
            labelVarX_OAS = new Label();
            textBoxVarX_OAS = new TextBox();
            groupBoxOutput_OAS = new GroupBox();
            labelRezalt_OAS = new Label();
            textBoxResult_OAS = new TextBox();
            buttonDone_OAS = new Button();
            buttonHelp_OAS = new Button();
            pictureBox1 = new PictureBox();
            groupBoxTask_OAS.SuspendLayout();
            groupBoxInput_OAS.SuspendLayout();
            groupBoxOutput_OAS.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_OAS
            // 
            groupBoxTask_OAS.Controls.Add(labelTask_OAS);
            groupBoxTask_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxTask_OAS.ForeColor = Color.FromArgb(45, 45, 48);
            groupBoxTask_OAS.Location = new Point(18, 19);
            groupBoxTask_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Name = "groupBoxTask_OAS";
            groupBoxTask_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxTask_OAS.Size = new Size(530, 83);
            groupBoxTask_OAS.TabIndex = 0;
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
            labelTask_OAS.Size = new Size(524, 53);
            labelTask_OAS.TabIndex = 0;
            labelTask_OAS.Text = "Дано выражение F(x) = -1,4x³ + 2,3x² + 0,6x. Вычислить его значение при x = 5, результат вывести в TextBox. Округлить до трёх знаков после запятой.";
            labelTask_OAS.Click += labelTask_OAS_Click;
            // 
            // groupBoxInput_OAS
            // 
            groupBoxInput_OAS.Controls.Add(labelVarX_OAS);
            groupBoxInput_OAS.Controls.Add(textBoxVarX_OAS);
            groupBoxInput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxInput_OAS.ForeColor = Color.FromArgb(45, 45, 48);
            groupBoxInput_OAS.Location = new Point(18, 157);
            groupBoxInput_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxInput_OAS.Name = "groupBoxInput_OAS";
            groupBoxInput_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxInput_OAS.Size = new Size(251, 128);
            groupBoxInput_OAS.TabIndex = 1;
            groupBoxInput_OAS.TabStop = false;
            groupBoxInput_OAS.Text = "Ввод данных";
            // 
            // labelVarX_OAS
            // 
            labelVarX_OAS.AutoSize = true;
            labelVarX_OAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelVarX_OAS.Location = new Point(6, 63);
            labelVarX_OAS.Name = "labelVarX_OAS";
            labelVarX_OAS.Size = new Size(105, 23);
            labelVarX_OAS.TabIndex = 0;
            labelVarX_OAS.Text = "Значение X:";
            labelVarX_OAS.Click += labelVarX_OAS_Click;
            // 
            // textBoxVarX_OAS
            // 
            textBoxVarX_OAS.BackColor = Color.White;
            textBoxVarX_OAS.Cursor = Cursors.IBeam;
            textBoxVarX_OAS.Font = new Font("Segoe UI", 10F);
            textBoxVarX_OAS.Location = new Point(126, 63);
            textBoxVarX_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxVarX_OAS.Name = "textBoxVarX_OAS";
            textBoxVarX_OAS.Size = new Size(119, 30);
            textBoxVarX_OAS.TabIndex = 0;
            textBoxVarX_OAS.TextChanged += textBoxVarX_OAS_TextChanged;
            textBoxVarX_OAS.KeyPress += textBoxVarX_OAS_KeyPress;
            // 
            // groupBoxOutput_OAS
            // 
            groupBoxOutput_OAS.Controls.Add(labelRezalt_OAS);
            groupBoxOutput_OAS.Controls.Add(textBoxResult_OAS);
            groupBoxOutput_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            groupBoxOutput_OAS.ForeColor = Color.FromArgb(45, 45, 48);
            groupBoxOutput_OAS.Location = new Point(288, 157);
            groupBoxOutput_OAS.Margin = new Padding(3, 4, 3, 4);
            groupBoxOutput_OAS.Name = "groupBoxOutput_OAS";
            groupBoxOutput_OAS.Padding = new Padding(3, 4, 3, 4);
            groupBoxOutput_OAS.Size = new Size(265, 128);
            groupBoxOutput_OAS.TabIndex = 2;
            groupBoxOutput_OAS.TabStop = false;
            groupBoxOutput_OAS.Text = "Вывод данных";
            groupBoxOutput_OAS.Enter += groupBoxOutput_OAS_Enter;
            // 
            // labelRezalt_OAS
            // 
            labelRezalt_OAS.AutoSize = true;
            labelRezalt_OAS.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelRezalt_OAS.Location = new Point(6, 63);
            labelRezalt_OAS.Name = "labelRezalt_OAS";
            labelRezalt_OAS.Size = new Size(90, 23);
            labelRezalt_OAS.TabIndex = 1;
            labelRezalt_OAS.Text = "Результат:";
            labelRezalt_OAS.Click += label1_Click;
            // 
            // textBoxResult_OAS
            // 
            textBoxResult_OAS.BackColor = Color.White;
            textBoxResult_OAS.Cursor = Cursors.IBeam;
            textBoxResult_OAS.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            textBoxResult_OAS.Location = new Point(110, 63);
            textBoxResult_OAS.Margin = new Padding(3, 4, 3, 4);
            textBoxResult_OAS.Name = "textBoxResult_OAS";
            textBoxResult_OAS.ReadOnly = true;
            textBoxResult_OAS.Size = new Size(132, 32);
            textBoxResult_OAS.TabIndex = 0;
            textBoxResult_OAS.TextAlign = HorizontalAlignment.Center;
            textBoxResult_OAS.TextChanged += textBoxResult_OAS_TextChanged;
            // 
            // buttonDone_OAS
            // 
            buttonDone_OAS.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            buttonDone_OAS.Location = new Point(418, 312);
            buttonDone_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonDone_OAS.Name = "buttonDone_OAS";
            buttonDone_OAS.Size = new Size(141, 51);
            buttonDone_OAS.TabIndex = 3;
            buttonDone_OAS.Text = "Выполнить";
            buttonDone_OAS.UseVisualStyleBackColor = true;
            buttonDone_OAS.Click += buttonDone_OAS_Click;
            // 
            // buttonHelp_OAS
            // 
            buttonHelp_OAS.FlatStyle = FlatStyle.Flat;
            buttonHelp_OAS.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonHelp_OAS.Location = new Point(353, 312);
            buttonHelp_OAS.Margin = new Padding(3, 4, 3, 4);
            buttonHelp_OAS.Name = "buttonHelp_OAS";
            buttonHelp_OAS.Size = new Size(59, 51);
            buttonHelp_OAS.TabIndex = 4;
            buttonHelp_OAS.Text = "?";
            buttonHelp_OAS.UseVisualStyleBackColor = true;
            buttonHelp_OAS.Click += buttonHelp_OAS_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(105, 109);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(339, 49);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(571, 376);
            Controls.Add(pictureBox1);
            Controls.Add(buttonHelp_OAS);
            Controls.Add(buttonDone_OAS);
            Controls.Add(groupBoxOutput_OAS);
            Controls.Add(groupBoxInput_OAS);
            Controls.Add(groupBoxTask_OAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0  | Вариант 5 | Олонцев А.С.";
            Load += FormMain_Load;
            groupBoxTask_OAS.ResumeLayout(false);
            groupBoxInput_OAS.ResumeLayout(false);
            groupBoxInput_OAS.PerformLayout();
            groupBoxOutput_OAS.ResumeLayout(false);
            groupBoxOutput_OAS.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private PictureBox pictureBox1;
        private Label labelRezalt_OAS;
    }
}
