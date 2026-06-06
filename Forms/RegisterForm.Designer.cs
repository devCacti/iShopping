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
            _seePasswordCheckBox = new CheckBox();
            _seeConfirmPasswordCheckBox = new CheckBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 103);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 0;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 159);
            label2.Name = "label2";
            label2.Size = new Size(124, 20);
            label2.TabIndex = 1;
            label2.Text = "Nome (Opcional)";
            // 
            // _usernameTextBox
            // 
            _usernameTextBox.Location = new Point(14, 125);
            _usernameTextBox.Name = "_usernameTextBox";
            _usernameTextBox.Size = new Size(331, 27);
            _usernameTextBox.TabIndex = 2;
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(14, 181);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(331, 27);
            _nameTextBox.TabIndex = 3;
            // 
            // _passwordTextBox
            // 
            _passwordTextBox.Location = new Point(14, 259);
            _passwordTextBox.Name = "_passwordTextBox";
            _passwordTextBox.Size = new Size(276, 27);
            _passwordTextBox.TabIndex = 4;
            _passwordTextBox.UseSystemPasswordChar = true;
            // 
            // _confirmPasswordTextBox
            // 
            _confirmPasswordTextBox.Location = new Point(14, 315);
            _confirmPasswordTextBox.Name = "_confirmPasswordTextBox";
            _confirmPasswordTextBox.Size = new Size(276, 27);
            _confirmPasswordTextBox.TabIndex = 5;
            _confirmPasswordTextBox.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 236);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 6;
            label3.Text = "Palavra-Passe";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 292);
            label4.Name = "label4";
            label4.Size = new Size(167, 20);
            label4.TabIndex = 7;
            label4.Text = "Confirmar Palavra-Passe";
            // 
            // _registerButton
            // 
            _registerButton.Location = new Point(217, 369);
            _registerButton.Name = "_registerButton";
            _registerButton.Size = new Size(128, 29);
            _registerButton.TabIndex = 8;
            _registerButton.Text = "Registar";
            _registerButton.UseVisualStyleBackColor = true;
            _registerButton.Click += RegisterButton_Click;
            // 
            // _haveAnAccountLink
            // 
            _haveAnAccountLink.AutoSize = true;
            _haveAnAccountLink.Location = new Point(14, 375);
            _haveAnAccountLink.Name = "_haveAnAccountLink";
            _haveAnAccountLink.Size = new Size(114, 20);
            _haveAnAccountLink.TabIndex = 9;
            _haveAnAccountLink.TabStop = true;
            _haveAnAccountLink.Text = "Já tenho conta...";
            _haveAnAccountLink.LinkClicked += HaveAnAccountLink_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 16F);
            label5.Location = new Point(66, 36);
            label5.Name = "label5";
            label5.Size = new Size(224, 37);
            label5.TabIndex = 10;
            label5.Text = "REGISTAR CONTA";
            // 
            // _seePasswordCheckBox
            // 
            _seePasswordCheckBox.AutoSize = true;
            _seePasswordCheckBox.Location = new Point(296, 262);
            _seePasswordCheckBox.Name = "_seePasswordCheckBox";
            _seePasswordCheckBox.Size = new Size(52, 24);
            _seePasswordCheckBox.TabIndex = 11;
            _seePasswordCheckBox.Text = "Ver";
            _seePasswordCheckBox.UseVisualStyleBackColor = true;
            _seePasswordCheckBox.CheckedChanged += SeePasswordCheckBox_CheckedChanged;
            // 
            // _seeConfirmPasswordCheckBox
            // 
            _seeConfirmPasswordCheckBox.AutoSize = true;
            _seeConfirmPasswordCheckBox.Location = new Point(296, 318);
            _seeConfirmPasswordCheckBox.Name = "_seeConfirmPasswordCheckBox";
            _seeConfirmPasswordCheckBox.Size = new Size(52, 24);
            _seeConfirmPasswordCheckBox.TabIndex = 12;
            _seeConfirmPasswordCheckBox.Text = "Ver";
            _seeConfirmPasswordCheckBox.UseVisualStyleBackColor = true;
            _seeConfirmPasswordCheckBox.CheckedChanged += SeeConfirmPasswordCheckBox_CheckedChanged;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(354, 427);
            Controls.Add(_seeConfirmPasswordCheckBox);
            Controls.Add(_seePasswordCheckBox);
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
        private CheckBox _seePasswordCheckBox;
        private CheckBox _seeConfirmPasswordCheckBox;
    }
}