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
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 72);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 143);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 1;
            label2.Text = "Palavra-Passe";
            // 
            // _usernameTextBox
            // 
            _usernameTextBox.Location = new Point(11, 95);
            _usernameTextBox.Name = "_usernameTextBox";
            _usernameTextBox.Size = new Size(283, 27);
            _usernameTextBox.TabIndex = 2;
            // 
            // _passwordTextBox
            // 
            _passwordTextBox.Location = new Point(11, 165);
            _passwordTextBox.Name = "_passwordTextBox";
            _passwordTextBox.Size = new Size(283, 27);
            _passwordTextBox.TabIndex = 3;
            _passwordTextBox.UseSystemPasswordChar = true;
            // 
            // _createAccountLink
            // 
            _createAccountLink.AutoSize = true;
            _createAccountLink.Location = new Point(11, 217);
            _createAccountLink.Name = "_createAccountLink";
            _createAccountLink.Size = new Size(129, 20);
            _createAccountLink.TabIndex = 4;
            _createAccountLink.TabStop = true;
            _createAccountLink.Text = "Não tenho conta...";
            _createAccountLink.LinkClicked += CreateAccountLink_LinkClicked;
            // 
            // _loginButton
            // 
            _loginButton.Location = new Point(170, 212);
            _loginButton.Name = "_loginButton";
            _loginButton.Size = new Size(125, 29);
            _loginButton.TabIndex = 5;
            _loginButton.Text = "Login";
            _loginButton.UseVisualStyleBackColor = true;
            _loginButton.Click += LoginButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16F);
            label3.Location = new Point(107, 12);
            label3.Name = "label3";
            label3.Size = new Size(95, 37);
            label3.TabIndex = 6;
            label3.Text = "LOGIN";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(309, 259);
            Controls.Add(label3);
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
        private Label label3;
    }
}