namespace iShopping.Forms
{
    partial class MainForm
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
            _manageProductTypesButton = new Button();
            _logoutButton = new Button();
            _usernameLabel = new Label();
            label2 = new Label();
            _manageShoppingListsButton = new Button();
            _manageProductsButton = new Button();
            _manageUsersButton = new Button();
            SuspendLayout();
            // 
            // _manageProductTypesButton
            // 
            _manageProductTypesButton.Location = new Point(279, 237);
            _manageProductTypesButton.Margin = new Padding(3, 2, 3, 2);
            _manageProductTypesButton.Name = "_manageProductTypesButton";
            _manageProductTypesButton.Size = new Size(150, 25);
            _manageProductTypesButton.TabIndex = 0;
            _manageProductTypesButton.Text = "Manage Product Types";
            _manageProductTypesButton.UseVisualStyleBackColor = true;
            _manageProductTypesButton.Click += ProductTypesButton_Click;
            // 
            // _logoutButton
            // 
            _logoutButton.Location = new Point(613, 8);
            _logoutButton.Name = "_logoutButton";
            _logoutButton.Size = new Size(75, 31);
            _logoutButton.TabIndex = 1;
            _logoutButton.Text = "LogOut";
            _logoutButton.UseVisualStyleBackColor = true;
            _logoutButton.Click += LogOutButton_Click;
            // 
            // _usernameLabel
            // 
            _usernameLabel.Font = new Font("Segoe UI", 12F);
            _usernameLabel.Location = new Point(408, 8);
            _usernameLabel.Name = "_usernameLabel";
            _usernameLabel.RightToLeft = RightToLeft.Yes;
            _usernameLabel.Size = new Size(199, 30);
            _usernameLabel.TabIndex = 2;
            _usernameLabel.Text = "O nome do user fica aqui";
            _usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(12, 10);
            label2.Name = "label2";
            label2.Size = new Size(168, 25);
            label2.TabIndex = 3;
            label2.Text = "Painel de Controlo";
            // 
            // _manageShoppingListsButton
            // 
            _manageShoppingListsButton.Font = new Font("Segoe UI", 16F);
            _manageShoppingListsButton.ImageAlign = ContentAlignment.TopCenter;
            _manageShoppingListsButton.Location = new Point(51, 104);
            _manageShoppingListsButton.Name = "_manageShoppingListsButton";
            _manageShoppingListsButton.Size = new Size(150, 125);
            _manageShoppingListsButton.TabIndex = 4;
            _manageShoppingListsButton.Text = "Manage Shopping Lists";
            _manageShoppingListsButton.UseVisualStyleBackColor = true;
            _manageShoppingListsButton.Click += ManageShoppingListsButton_Click;
            // 
            // _manageProductsButton
            // 
            _manageProductsButton.Font = new Font("Segoe UI", 16F);
            _manageProductsButton.Location = new Point(279, 107);
            _manageProductsButton.Name = "_manageProductsButton";
            _manageProductsButton.Size = new Size(150, 125);
            _manageProductsButton.TabIndex = 5;
            _manageProductsButton.Text = "Manage Products";
            _manageProductsButton.UseVisualStyleBackColor = true;
            _manageProductsButton.Click += ManageProductsButton_Click;
            // 
            // _manageUsersButton
            // 
            _manageUsersButton.Font = new Font("Segoe UI", 16F);
            _manageUsersButton.Location = new Point(482, 107);
            _manageUsersButton.Name = "_manageUsersButton";
            _manageUsersButton.Size = new Size(150, 125);
            _manageUsersButton.TabIndex = 6;
            _manageUsersButton.Text = "Manage Users";
            _manageUsersButton.UseVisualStyleBackColor = true;
            _manageUsersButton.Click += ManageUsersButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(_manageUsersButton);
            Controls.Add(_manageProductsButton);
            Controls.Add(_manageShoppingListsButton);
            Controls.Add(label2);
            Controls.Add(_usernameLabel);
            Controls.Add(_logoutButton);
            Controls.Add(_manageProductTypesButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button _manageProductTypesButton;
        private Button _logoutButton;
        private Label _usernameLabel;
        private Label label2;
        private Button _manageShoppingListsButton;
        private Button _manageProductsButton;
        private Button _manageUsersButton;
    }
}