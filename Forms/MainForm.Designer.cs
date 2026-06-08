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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            _manageProductTypesButton = new Button();
            _logoutButton = new Button();
            _usernameLabel = new Label();
            label2 = new Label();
            _manageShoppingListsButton = new Button();
            _manageProductsButton = new Button();
            _manageUsersButton = new Button();
            ManageBudgetButton = new Button();
            button1 = new Button();
            _openListsListView = new ListView();
            label1 = new Label();
            SuspendLayout();
            // 
            // _manageProductTypesButton
            // 
            resources.ApplyResources(_manageProductTypesButton, "_manageProductTypesButton");
            _manageProductTypesButton.Name = "_manageProductTypesButton";
            _manageProductTypesButton.UseVisualStyleBackColor = true;
            _manageProductTypesButton.Click += ProductTypesButton_Click;
            // 
            // _logoutButton
            // 
            resources.ApplyResources(_logoutButton, "_logoutButton");
            _logoutButton.Name = "_logoutButton";
            _logoutButton.UseVisualStyleBackColor = true;
            _logoutButton.Click += LogOutButton_Click;
            // 
            // _usernameLabel
            // 
            resources.ApplyResources(_usernameLabel, "_usernameLabel");
            _usernameLabel.Name = "_usernameLabel";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // _manageShoppingListsButton
            // 
            resources.ApplyResources(_manageShoppingListsButton, "_manageShoppingListsButton");
            _manageShoppingListsButton.Name = "_manageShoppingListsButton";
            _manageShoppingListsButton.UseVisualStyleBackColor = true;
            _manageShoppingListsButton.Click += ManageShoppingListsButton_Click;
            // 
            // _manageProductsButton
            // 
            resources.ApplyResources(_manageProductsButton, "_manageProductsButton");
            _manageProductsButton.Name = "_manageProductsButton";
            _manageProductsButton.UseVisualStyleBackColor = true;
            _manageProductsButton.Click += ManageProductsButton_Click;
            // 
            // _manageUsersButton
            // 
            resources.ApplyResources(_manageUsersButton, "_manageUsersButton");
            _manageUsersButton.Name = "_manageUsersButton";
            _manageUsersButton.UseVisualStyleBackColor = true;
            _manageUsersButton.Click += ManageUsersButton_Click;
            // 
            // ManageBudgetButton
            // 
            resources.ApplyResources(ManageBudgetButton, "ManageBudgetButton");
            ManageBudgetButton.Name = "ManageBudgetButton";
            ManageBudgetButton.UseVisualStyleBackColor = true;
            ManageBudgetButton.Click += ManageBudgetButton_Click;
            // 
            // button1
            // 
            resources.ApplyResources(button1, "button1");
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += ViewReports_Click;
            // 
            // _openListsListView
            // 
            resources.ApplyResources(_openListsListView, "_openListsListView");
            _openListsListView.Name = "_openListsListView";
            _openListsListView.UseCompatibleStateImageBehavior = false;
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(_openListsListView);
            Controls.Add(button1);
            Controls.Add(ManageBudgetButton);
            Controls.Add(_manageUsersButton);
            Controls.Add(_manageProductsButton);
            Controls.Add(_manageShoppingListsButton);
            Controls.Add(label2);
            Controls.Add(_usernameLabel);
            Controls.Add(_logoutButton);
            Controls.Add(_manageProductTypesButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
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
        private Button button1;
        private ListView _openListsListView;
        private Label label1;
    }
}