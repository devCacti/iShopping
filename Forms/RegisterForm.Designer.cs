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
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 62);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // _usernameTextBox
            // 
            _usernameTextBox.Location = new Point(12, 32);
            _usernameTextBox.Name = "_usernameTextBox";
            _usernameTextBox.Size = new Size(192, 27);
            _usernameTextBox.TabIndex = 2;
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(12, 85);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(192, 27);
            _nameTextBox.TabIndex = 3;
            // 
            // _passwordTextBox
            // 
            _passwordTextBox.Location = new Point(12, 138);
            _passwordTextBox.Name = "_passwordTextBox";
            _passwordTextBox.Size = new Size(192, 27);
            _passwordTextBox.TabIndex = 4;
            // 
            // _confirmPasswordTextBox
            // 
            _confirmPasswordTextBox.Location = new Point(12, 191);
            _confirmPasswordTextBox.Name = "_confirmPasswordTextBox";
            _confirmPasswordTextBox.Size = new Size(192, 27);
            _confirmPasswordTextBox.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 115);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 6;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 168);
            label4.Name = "label4";
            label4.Size = new Size(127, 20);
            label4.TabIndex = 7;
            label4.Text = "Confirm Password";
            // 
            // _registerButton
            // 
            _registerButton.Location = new Point(12, 255);
            _registerButton.Name = "_registerButton";
            _registerButton.Size = new Size(191, 29);
            _registerButton.TabIndex = 8;
            _registerButton.Text = "Register";
            _registerButton.UseVisualStyleBackColor = true;
            _registerButton.Click += RegisterButton_Click;
            // 
            // _haveAnAccountLink
            // 
            _haveAnAccountLink.AutoSize = true;
            _haveAnAccountLink.Location = new Point(13, 221);
            _haveAnAccountLink.Name = "_haveAnAccountLink";
            _haveAnAccountLink.Size = new Size(126, 20);
            _haveAnAccountLink.TabIndex = 9;
            _haveAnAccountLink.TabStop = true;
            _haveAnAccountLink.Text = "Have an account?";
            _haveAnAccountLink.LinkClicked += HaveAnAccountLink_LinkClicked;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
    }
}