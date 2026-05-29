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
            ManageBudgetButton = new Button();
            SuspendLayout();
            // 
            // _manageProductTypesButton
            // 
            _manageProductTypesButton.Location = new Point(399, 395);
            _manageProductTypesButton.Margin = new Padding(4, 3, 4, 3);
            _manageProductTypesButton.Name = "_manageProductTypesButton";
            _manageProductTypesButton.Size = new Size(214, 42);
            _manageProductTypesButton.TabIndex = 0;
            _manageProductTypesButton.Text = "Manage Product Types";
            _manageProductTypesButton.UseVisualStyleBackColor = true;
            _manageProductTypesButton.Click += ProductTypesButton_Click;
            // 
            // _logoutButton
            // 
            _logoutButton.Location = new Point(876, 13);
            _logoutButton.Margin = new Padding(4, 5, 4, 5);
            _logoutButton.Name = "_logoutButton";
            _logoutButton.Size = new Size(107, 52);
            _logoutButton.TabIndex = 1;
            _logoutButton.Text = "LogOut";
            _logoutButton.UseVisualStyleBackColor = true;
            _logoutButton.Click += LogOutButton_Click;
            // 
            // _usernameLabel
            // 
            _usernameLabel.Font = new Font("Segoe UI", 12F);
            _usernameLabel.Location = new Point(583, 13);
            _usernameLabel.Margin = new Padding(4, 0, 4, 0);
            _usernameLabel.Name = "_usernameLabel";
            _usernameLabel.RightToLeft = RightToLeft.Yes;
            _usernameLabel.Size = new Size(284, 50);
            _usernameLabel.TabIndex = 2;
            _usernameLabel.Text = "O nome do user fica aqui";
            _usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(17, 17);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(245, 38);
            label2.TabIndex = 3;
            label2.Text = "Painel de Controlo";
            // 
            // _manageShoppingListsButton
            // 
            _manageShoppingListsButton.Font = new Font("Segoe UI", 16F);
            _manageShoppingListsButton.ImageAlign = ContentAlignment.TopCenter;
            _manageShoppingListsButton.Location = new Point(73, 178);
            _manageShoppingListsButton.Margin = new Padding(4, 5, 4, 5);
            _manageShoppingListsButton.Name = "_manageShoppingListsButton";
            _manageShoppingListsButton.Size = new Size(214, 208);
            _manageShoppingListsButton.TabIndex = 4;
            _manageShoppingListsButton.Text = "Manage Shopping Lists";
            _manageShoppingListsButton.UseVisualStyleBackColor = true;
            _manageShoppingListsButton.Click += ManageShoppingListsButton_Click;
            // 
            // _manageProductsButton
            // 
            _manageProductsButton.Font = new Font("Segoe UI", 16F);
            _manageProductsButton.Location = new Point(399, 178);
            _manageProductsButton.Margin = new Padding(4, 5, 4, 5);
            _manageProductsButton.Name = "_manageProductsButton";
            _manageProductsButton.Size = new Size(214, 208);
            _manageProductsButton.TabIndex = 5;
            _manageProductsButton.Text = "Manage Products";
            _manageProductsButton.UseVisualStyleBackColor = true;
            _manageProductsButton.Click += ManageProductsButton_Click;
            // 
            // _manageUsersButton
            // 
            _manageUsersButton.Font = new Font("Segoe UI", 16F);
            _manageUsersButton.Location = new Point(717, 178);
            _manageUsersButton.Margin = new Padding(4, 5, 4, 5);
            _manageUsersButton.Name = "_manageUsersButton";
            _manageUsersButton.Size = new Size(214, 208);
            _manageUsersButton.TabIndex = 6;
            _manageUsersButton.Text = "Manage Users";
            _manageUsersButton.UseVisualStyleBackColor = true;
            _manageUsersButton.Click += ManageUsersButton_Click;
            // 
            // ManageBudgetButton
            // 
            ManageBudgetButton.Location = new Point(73, 417);
            ManageBudgetButton.Name = "ManageBudgetButton";
            ManageBudgetButton.Size = new Size(214, 86);
            ManageBudgetButton.TabIndex = 7;
            ManageBudgetButton.Text = "Gerir Orçamento";
            ManageBudgetButton.UseVisualStyleBackColor = true;
            ManageBudgetButton.Click += ManageBudgetButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 563);
            Controls.Add(ManageBudgetButton);
            Controls.Add(_manageUsersButton);
            Controls.Add(_manageProductsButton);
            Controls.Add(_manageShoppingListsButton);
            Controls.Add(label2);
            Controls.Add(_usernameLabel);
            Controls.Add(_logoutButton);
            Controls.Add(_manageProductTypesButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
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
        private Button ManageBudgetButton;
    }
}