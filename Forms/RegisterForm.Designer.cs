namespace iShopping.Forms
{
    partial class RegisterForm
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
            label1 = new Label();
            label2 = new Label();
            _usernameTextBox = new TextBox();
            _nameTextBox = new TextBox();
            _passwordTextBox = new TextBox();
            _confirmPasswordTextBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            _registerButton = new Button();
            _haveAnAccountLink = new LinkLabel();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 77);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 119);
            label2.Name = "label2";
            label2.Size = new Size(96, 15);
            label2.TabIndex = 1;
            label2.Text = "Name (Optional)";
            // 
            // _usernameTextBox
            // 
            _usernameTextBox.Location = new Point(12, 94);
            _usernameTextBox.Margin = new Padding(3, 2, 3, 2);
            _usernameTextBox.Name = "_usernameTextBox";
            _usernameTextBox.Size = new Size(290, 23);
            _usernameTextBox.TabIndex = 2;
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(12, 136);
            _nameTextBox.Margin = new Padding(3, 2, 3, 2);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(290, 23);
            _nameTextBox.TabIndex = 3;
            // 
            // _passwordTextBox
            // 
            _passwordTextBox.Location = new Point(12, 194);
            _passwordTextBox.Margin = new Padding(3, 2, 3, 2);
            _passwordTextBox.Name = "_passwordTextBox";
            _passwordTextBox.Size = new Size(290, 23);
            _passwordTextBox.TabIndex = 4;
            // 
            // _confirmPasswordTextBox
            // 
            _confirmPasswordTextBox.Location = new Point(12, 236);
            _confirmPasswordTextBox.Margin = new Padding(3, 2, 3, 2);
            _confirmPasswordTextBox.Name = "_confirmPasswordTextBox";
            _confirmPasswordTextBox.Size = new Size(290, 23);
            _confirmPasswordTextBox.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 177);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 6;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 219);
            label4.Name = "label4";
            label4.Size = new Size(104, 15);
            label4.TabIndex = 7;
            label4.Text = "Confirm Password";
            // 
            // _registerButton
            // 
            _registerButton.Location = new Point(190, 277);
            _registerButton.Margin = new Padding(3, 2, 3, 2);
            _registerButton.Name = "_registerButton";
            _registerButton.Size = new Size(112, 22);
            _registerButton.TabIndex = 8;
            _registerButton.Text = "Register";
            _registerButton.UseVisualStyleBackColor = true;
            _registerButton.Click += RegisterButton_Click;
            // 
            // _haveAnAccountLink
            // 
            _haveAnAccountLink.AutoSize = true;
            _haveAnAccountLink.Location = new Point(12, 281);
            _haveAnAccountLink.Name = "_haveAnAccountLink";
            _haveAnAccountLink.Size = new Size(101, 15);
            _haveAnAccountLink.TabIndex = 9;
            _haveAnAccountLink.TabStop = true;
            _haveAnAccountLink.Text = "Have an account?";
            _haveAnAccountLink.LinkClicked += HaveAnAccountLink_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 16F);
            label5.Location = new Point(96, 26);
            label5.Name = "label5";
            label5.Size = new Size(106, 30);
            label5.TabIndex = 10;
            label5.Text = "REGISTER";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(310, 320);
            Controls.Add(label5);
            Controls.Add(_haveAnAccountLink);
            Controls.Add(_registerButton);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(_confirmPasswordTextBox);
            Controls.Add(_passwordTextBox);
            Controls.Add(_nameTextBox);
            Controls.Add(_usernameTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox _usernameTextBox;
        private TextBox _nameTextBox;
        private TextBox _passwordTextBox;
        private TextBox _confirmPasswordTextBox;
        private Label label3;
        private Label label4;
        private Button _registerButton;
        private LinkLabel _haveAnAccountLink;
        private Label label5;
    }
}