namespace iShopping.Forms
{
    partial class BudgetsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            _nameTextBox = new TextBox();
            label1 = new Label();
            _maxValueNumericUpDown = new NumericUpDown();
            label4 = new Label();
            button = new Button();
            progressBar1 = new ProgressBar();
            label2 = new Label();
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)_maxValueNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(12, 101);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(355, 27);
            _nameTextBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 78);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 9;
            label1.Text = "Name";
            // 
            // _maxValueNumericUpDown
            // 
            _maxValueNumericUpDown.DecimalPlaces = 2;
            _maxValueNumericUpDown.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            _maxValueNumericUpDown.Location = new Point(12, 335);
            _maxValueNumericUpDown.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            _maxValueNumericUpDown.Name = "_maxValueNumericUpDown";
            _maxValueNumericUpDown.Size = new Size(355, 27);
            _maxValueNumericUpDown.TabIndex = 10;
            _maxValueNumericUpDown.ThousandsSeparator = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 312);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 13;
            label4.Text = "Max Value";
            // 
            // button
            // 
            button.Location = new Point(273, 409);
            button.Name = "button";
            button.Size = new Size(94, 29);
            button.TabIndex = 14;
            button.Text = "button1";
            button.UseVisualStyleBackColor = true;
            button.Click += SaveBudget_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(12, 12);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(355, 29);
            progressBar1.TabIndex = 15;
            progressBar1.Value = 50;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 413);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 16;
            label2.Text = "label2";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Janeiro", "Fevereiro", "Março", "Abril", "Maio", "Junho", "Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro" });
            comboBox1.Location = new Point(12, 207);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 17;
            // 
            // BudgetsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(707, 712);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(progressBar1);
            Controls.Add(button);
            Controls.Add(label4);
            Controls.Add(_maxValueNumericUpDown);
            Controls.Add(label1);
            Controls.Add(_nameTextBox);
            Name = "BudgetsForm";
            Text = "BudgetsForm";
            Load += BudgetsForm_Load;
            ((System.ComponentModel.ISupportInitialize)_maxValueNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox _nameTextBox;
        private Label label1;
        private NumericUpDown _maxValueNumericUpDown;
        private Label label4;
        private Button button;
        private ProgressBar progressBar1;
        private Label label2;
        private ComboBox comboBox1;
    }
}