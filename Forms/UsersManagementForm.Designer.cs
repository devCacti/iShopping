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
            label1 = new Label();
            _userNameTextBox = new TextBox();
            _nameTextBox = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // saveUserButton
            // 
            saveUserButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            saveUserButton.Location = new Point(163, 252);
            saveUserButton.Margin = new Padding(3, 4, 3, 4);
            saveUserButton.Name = "saveUserButton";
            saveUserButton.Size = new Size(241, 30);
            saveUserButton.TabIndex = 0;
            saveUserButton.Text = "Guardar Mudanças";
            saveUserButton.UseVisualStyleBackColor = true;
            saveUserButton.Click += SaveUserButton_Click;
            // 
            // _usersComboBox
            // 
            _usersComboBox.FlatStyle = FlatStyle.Popup;
            _usersComboBox.FormattingEnabled = true;
            _usersComboBox.Location = new Point(14, 16);
            _usersComboBox.Margin = new Padding(3, 4, 3, 4);
            _usersComboBox.Name = "_usersComboBox";
            _usersComboBox.Size = new Size(388, 28);
            _usersComboBox.TabIndex = 1;
            _usersComboBox.Text = "Choose a User";
            _usersComboBox.SelectedIndexChanged += UserSelected;
            // 
            // deleteUserButton
            // 
            deleteUserButton.ForeColor = Color.Red;
            deleteUserButton.Location = new Point(16, 252);
            deleteUserButton.Margin = new Padding(3, 4, 3, 4);
            deleteUserButton.Name = "deleteUserButton";
            deleteUserButton.Size = new Size(141, 30);
            deleteUserButton.TabIndex = 2;
            deleteUserButton.Text = "Eliminar";
            deleteUserButton.UseVisualStyleBackColor = true;
            deleteUserButton.Click += DeleteUserButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 86);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 4;
            label1.Text = "Username";
            // 
            // _userNameTextBox
            // 
            _userNameTextBox.Location = new Point(14, 110);
            _userNameTextBox.Margin = new Padding(3, 4, 3, 4);
            _userNameTextBox.Name = "_userNameTextBox";
            _userNameTextBox.Size = new Size(388, 27);
            _userNameTextBox.TabIndex = 12;
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(14, 184);
            _nameTextBox.Margin = new Padding(3, 4, 3, 4);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(388, 27);
            _nameTextBox.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 160);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 13;
            label2.Text = "Nome";
            // 
            // UsersManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 295);
            Controls.Add(_nameTextBox);
            Controls.Add(label2);
            Controls.Add(_userNameTextBox);
            Controls.Add(label1);
            Controls.Add(deleteUserButton);
            Controls.Add(_usersComboBox);
            Controls.Add(saveUserButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "UsersManagementForm";
            Text = "User Management";
            FormClosed += UsersManagementForm_FormClosed;
            Load += UsersManagementForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button saveUserButton;
        private ComboBox _usersComboBox;
        private Button deleteUserButton;
        private Label label1;
        private TextBox _userNameTextBox;
        private TextBox _nameTextBox;
        private Label label2;
    }
}