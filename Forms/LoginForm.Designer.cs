namespace iShopping.Forms
{
    partial class LoginForm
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
            _passwordTextBox = new TextBox();
            _createAccountLink = new LinkLabel();
            _loginButton = new Button();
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
            label2.Size = new Size(70, 20);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // _usernameTextBox
            // 
            _usernameTextBox.Location = new Point(12, 32);
            _usernameTextBox.Name = "_usernameTextBox";
            _usernameTextBox.Size = new Size(125, 27);
            _usernameTextBox.TabIndex = 2;
            // 
            // _passwordTextBox
            // 
            _passwordTextBox.Location = new Point(12, 85);
            _passwordTextBox.Name = "_passwordTextBox";
            _passwordTextBox.Size = new Size(125, 27);
            _passwordTextBox.TabIndex = 3;
            // 
            // _createAccountLink
            // 
            _createAccountLink.AutoSize = true;
            _createAccountLink.Location = new Point(12, 115);
            _createAccountLink.Name = "_createAccountLink";
            _createAccountLink.Size = new Size(108, 20);
            _createAccountLink.TabIndex = 4;
            _createAccountLink.TabStop = true;
            _createAccountLink.Text = "Create account";
            _createAccountLink.LinkClicked += CreateAccountLink_LinkClicked;
            // 
            // _loginButton
            // 
            _loginButton.Location = new Point(12, 138);
            _loginButton.Name = "_loginButton";
            _loginButton.Size = new Size(125, 29);
            _loginButton.TabIndex = 5;
            _loginButton.Text = "Login";
            _loginButton.UseVisualStyleBackColor = true;
            _loginButton.Click += LoginButton_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(_loginButton);
            Controls.Add(_createAccountLink);
            Controls.Add(_passwordTextBox);
            Controls.Add(_usernameTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox _usernameTextBox;
        private TextBox _passwordTextBox;
        private LinkLabel _createAccountLink;
        private Button _loginButton;
    }
}