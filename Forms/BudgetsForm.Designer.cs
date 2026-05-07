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
            _budgets = new DataGridView();
            _newButton = new Button();
            _saveButton = new Button();
            _editButton = new Button();
            _deleteButton = new Button();
            _nameTextBox = new TextBox();
            _monthComboBox = new ComboBox();
            _yearNumericUpDown = new NumericUpDown();
            label1 = new Label();
            _maxValueNumericUpDown = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)_budgets).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_yearNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_maxValueNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // _budgets
            // 
            _budgets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _budgets.Location = new Point(12, 12);
            _budgets.Name = "_budgets";
            _budgets.RowHeadersWidth = 51;
            _budgets.Size = new Size(535, 283);
            _budgets.TabIndex = 0;
            _budgets.CellClick += Budgets_CellClick;
            // 
            // _newButton
            // 
            _newButton.Location = new Point(579, 204);
            _newButton.Name = "_newButton";
            _newButton.Size = new Size(94, 29);
            _newButton.TabIndex = 1;
            _newButton.Text = "New";
            _newButton.UseVisualStyleBackColor = true;
            _newButton.Click += NewButton_Click;
            // 
            // _saveButton
            // 
            _saveButton.Location = new Point(679, 204);
            _saveButton.Name = "_saveButton";
            _saveButton.Size = new Size(94, 29);
            _saveButton.TabIndex = 2;
            _saveButton.Text = "Save";
            _saveButton.UseVisualStyleBackColor = true;
            _saveButton.Click += SaveButton_Click;
            // 
            // _editButton
            // 
            _editButton.Location = new Point(579, 239);
            _editButton.Name = "_editButton";
            _editButton.Size = new Size(94, 29);
            _editButton.TabIndex = 3;
            _editButton.Text = "Edit";
            _editButton.UseVisualStyleBackColor = true;
            _editButton.Click += EditButton_Click;
            // 
            // _deleteButton
            // 
            _deleteButton.Location = new Point(679, 239);
            _deleteButton.Name = "_deleteButton";
            _deleteButton.Size = new Size(94, 29);
            _deleteButton.TabIndex = 4;
            _deleteButton.Text = "Delete";
            _deleteButton.UseVisualStyleBackColor = true;
            _deleteButton.Click += DeleteButton_Click;
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(553, 35);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(235, 27);
            _nameTextBox.TabIndex = 5;
            // 
            // _monthComboBox
            // 
            _monthComboBox.FormattingEnabled = true;
            _monthComboBox.Location = new Point(553, 88);
            _monthComboBox.Name = "_monthComboBox";
            _monthComboBox.Size = new Size(120, 28);
            _monthComboBox.TabIndex = 6;
            // 
            // _yearNumericUpDown
            // 
            _yearNumericUpDown.Location = new Point(679, 89);
            _yearNumericUpDown.Name = "_yearNumericUpDown";
            _yearNumericUpDown.Size = new Size(108, 27);
            _yearNumericUpDown.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(553, 12);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 9;
            label1.Text = "Name";
            // 
            // _maxValueNumericUpDown
            // 
            _maxValueNumericUpDown.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            _maxValueNumericUpDown.Location = new Point(553, 142);
            _maxValueNumericUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            _maxValueNumericUpDown.Name = "_maxValueNumericUpDown";
            _maxValueNumericUpDown.Size = new Size(235, 27);
            _maxValueNumericUpDown.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(553, 65);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 11;
            label2.Text = "Month";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(679, 65);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 12;
            label3.Text = "Year";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(553, 119);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.TabIndex = 13;
            label4.Text = "Max Value";
            // 
            // BudgetsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(_maxValueNumericUpDown);
            Controls.Add(label1);
            Controls.Add(_yearNumericUpDown);
            Controls.Add(_monthComboBox);
            Controls.Add(_nameTextBox);
            Controls.Add(_deleteButton);
            Controls.Add(_editButton);
            Controls.Add(_saveButton);
            Controls.Add(_newButton);
            Controls.Add(_budgets);
            Name = "BudgetsForm";
            Text = "BudgetsForm";
            ((System.ComponentModel.ISupportInitialize)_budgets).EndInit();
            ((System.ComponentModel.ISupportInitialize)_yearNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_maxValueNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView _budgets;
        private Button _newButton;
        private Button _saveButton;
        private Button _editButton;
        private Button _deleteButton;
        private TextBox _nameTextBox;
        private ComboBox _monthComboBox;
        private NumericUpDown _yearNumericUpDown;
        private Label label1;
        private NumericUpDown _maxValueNumericUpDown;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}