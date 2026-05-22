namespace iShopping.Forms
{
    partial class UsersManagementForm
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
            saveUserButton = new Button();
            _usersComboBox = new ComboBox();
            deleteUserButton = new Button();
            _createUserButton = new Button();
            label1 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label2 = new Label();
            textBox4 = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // saveUserButton
            // 
            saveUserButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            saveUserButton.Location = new Point(141, 363);
            saveUserButton.Name = "saveUserButton";
            saveUserButton.Size = new Size(211, 23);
            saveUserButton.TabIndex = 0;
            saveUserButton.Text = "Save";
            saveUserButton.UseVisualStyleBackColor = true;
            // 
            // _usersComboBox
            // 
            _usersComboBox.FlatStyle = FlatStyle.Popup;
            _usersComboBox.FormattingEnabled = true;
            _usersComboBox.Location = new Point(12, 12);
            _usersComboBox.Name = "_usersComboBox";
            _usersComboBox.Size = new Size(245, 23);
            _usersComboBox.TabIndex = 1;
            _usersComboBox.Text = "Choose a User";
            _usersComboBox.SelectedIndexChanged += UserSelected;
            // 
            // deleteUserButton
            // 
            deleteUserButton.ForeColor = Color.Red;
            deleteUserButton.Location = new Point(12, 363);
            deleteUserButton.Name = "deleteUserButton";
            deleteUserButton.Size = new Size(123, 23);
            deleteUserButton.TabIndex = 2;
            deleteUserButton.Text = "Delete";
            deleteUserButton.UseVisualStyleBackColor = true;
            // 
            // _createUserButton
            // 
            _createUserButton.FlatStyle = FlatStyle.Popup;
            _createUserButton.Location = new Point(263, 12);
            _createUserButton.Name = "_createUserButton";
            _createUserButton.Size = new Size(89, 23);
            _createUserButton.TabIndex = 3;
            _createUserButton.Text = "Create New";
            _createUserButton.UseVisualStyleBackColor = true;
            _createUserButton.Click += CreateUserButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 64);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 4;
            label1.Text = "label1";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(12, 236);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(340, 23);
            textBox3.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 218);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 10;
            label3.Text = "label3";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 82);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(340, 23);
            textBox1.TabIndex = 12;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 138);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(340, 23);
            textBox2.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 120);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 13;
            label2.Text = "label2";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(12, 291);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(340, 23);
            textBox4.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 273);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 15;
            label4.Text = "label4";
            // 
            // UsersManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 398);
            Controls.Add(textBox4);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(_createUserButton);
            Controls.Add(deleteUserButton);
            Controls.Add(_usersComboBox);
            Controls.Add(saveUserButton);
            Name = "UsersManagementForm";
            Text = "User Management";
            Load += UsersManagementForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button saveUserButton;
        private ComboBox _usersComboBox;
        private Button deleteUserButton;
        private Button _createUserButton;
        private Label label1;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox4;
        private Label label4;
    }
}