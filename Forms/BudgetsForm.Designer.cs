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
            _monthcombobox = new ComboBox();
            CreateBudgetButton = new Button();
            NullBudgetMessage = new Label();
            _yearComboBox = new ComboBox();
            label3 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)_maxValueNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(15, 124);
            _nameTextBox.Margin = new Padding(4);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(443, 31);
            _nameTextBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 95);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 9;
            label1.Text = "Name";
            // 
            // _maxValueNumericUpDown
            // 
            _maxValueNumericUpDown.DecimalPlaces = 2;
            _maxValueNumericUpDown.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            _maxValueNumericUpDown.Location = new Point(15, 282);
            _maxValueNumericUpDown.Margin = new Padding(4);
            _maxValueNumericUpDown.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            _maxValueNumericUpDown.Name = "_maxValueNumericUpDown";
            _maxValueNumericUpDown.Size = new Size(444, 31);
            _maxValueNumericUpDown.TabIndex = 10;
            _maxValueNumericUpDown.ThousandsSeparator = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 254);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(92, 25);
            label4.TabIndex = 13;
            label4.Text = "Max Value";
            // 
            // button
            // 
            button.Location = new Point(341, 324);
            button.Margin = new Padding(4);
            button.Name = "button";
            button.Size = new Size(118, 65);
            button.TabIndex = 14;
            button.Text = "Guardar Orçamento";
            button.UseVisualStyleBackColor = true;
            button.Click += SaveBudget_Click;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(566, 124);
            progressBar1.Margin = new Padding(4);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(455, 35);
            progressBar1.TabIndex = 15;
            progressBar1.Value = 50;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(728, 184);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 16;
            label2.Text = "label2";
            // 
            // _monthcombobox
            // 
            _monthcombobox.FormattingEnabled = true;
            _monthcombobox.Items.AddRange(new object[] { "Janeiro", "Fevereiro", "Março", "Abril", "Maio", "Junho", "Julho", "Agosto", "Setembro", "Outubro", "Novembro", "Dezembro" });
            _monthcombobox.Location = new Point(566, 15);
            _monthcombobox.Margin = new Padding(4);
            _monthcombobox.Name = "_monthcombobox";
            _monthcombobox.Size = new Size(295, 33);
            _monthcombobox.TabIndex = 17;
            _monthcombobox.SelectedIndexChanged += MonthComboBox_SelectedIndexChanged;
            // 
            // CreateBudgetButton
            // 
            CreateBudgetButton.Location = new Point(341, 164);
            CreateBudgetButton.Margin = new Padding(2);
            CreateBudgetButton.Name = "CreateBudgetButton";
            CreateBudgetButton.Size = new Size(118, 65);
            CreateBudgetButton.TabIndex = 18;
            CreateBudgetButton.Text = "Criar Orçamento";
            CreateBudgetButton.UseVisualStyleBackColor = true;
            CreateBudgetButton.Click += CreateBudgetButton_Click;
            // 
            // NullBudgetMessage
            // 
            NullBudgetMessage.AutoSize = true;
            NullBudgetMessage.Location = new Point(281, 95);
            NullBudgetMessage.Margin = new Padding(2, 0, 2, 0);
            NullBudgetMessage.Name = "NullBudgetMessage";
            NullBudgetMessage.Size = new Size(170, 25);
            NullBudgetMessage.TabIndex = 19;
            NullBudgetMessage.Text = "NullBudgetMessage";
            // 
            // _yearComboBox
            // 
            _yearComboBox.FormattingEnabled = true;
            _yearComboBox.Items.AddRange(new object[] { "2020", "2021", "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030" });
            _yearComboBox.Location = new Point(870, 15);
            _yearComboBox.Margin = new Padding(4);
            _yearComboBox.Name = "_yearComboBox";
            _yearComboBox.Size = new Size(150, 33);
            _yearComboBox.TabIndex = 20;
            _yearComboBox.SelectedIndexChanged += YearComboBox_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 36);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 21;
            label3.Text = "label3";
            // 
            // button1
            // 
            button1.Location = new Point(15, 324);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(118, 65);
            button1.TabIndex = 22;
            button1.Text = "Eliminar Orçamento";
            button1.UseVisualStyleBackColor = true;
            button1.Click += DeleteBudget_Click;
            // 
            // BudgetsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1036, 572);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(_yearComboBox);
            Controls.Add(NullBudgetMessage);
            Controls.Add(CreateBudgetButton);
            Controls.Add(_monthcombobox);
            Controls.Add(label2);
            Controls.Add(progressBar1);
            Controls.Add(button);
            Controls.Add(label4);
            Controls.Add(_maxValueNumericUpDown);
            Controls.Add(label1);
            Controls.Add(_nameTextBox);
            Margin = new Padding(4);
            Name = "BudgetsForm";
            Text = "BudgetsForm";
            FormClosed += BudgetsForm_FormClosed;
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
        private ComboBox _monthcombobox;
        private Button CreateBudgetButton;
        private Label NullBudgetMessage;
        private ComboBox _yearComboBox;
        private Label label3;
        private Button button1;
    }
}