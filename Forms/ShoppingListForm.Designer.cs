namespace iShopping.Forms
{
    partial class ShoppingListForm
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
            _productsComboBox = new ComboBox();
            _productTypesComboBox = new ComboBox();
            label2 = new Label();
            _shoppingListsListView = new ListView();
            _shoppingListNameLabel = new Label();
            _closeListButton = new Button();
            _listCreatedAtLabel = new Label();
            _listStatusLabel = new Label();
            label1 = new Label();
            label3 = new Label();
            _plannedItemsPanel = new FlowLayoutPanel();
            _unplannedItemsPanel = new FlowLayoutPanel();
            label4 = new Label();
            label5 = new Label();
            _priceUpDown = new NumericUpDown();
            _quantityUpDown = new NumericUpDown();
            label6 = new Label();
            label7 = new Label();
            _addItemButton = new Button();
            label8 = new Label();
            _notesTextBox = new TextBox();
            _listCompletionProgressBar = new ProgressBar();
            _pricePerUnitLabel = new Label();
            _unitLabel = new Label();
            _shopModeCheckBox = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)_priceUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_quantityUpDown).BeginInit();
            SuspendLayout();
            // 
            // _productsComboBox
            // 
            _productsComboBox.FlatStyle = FlatStyle.Flat;
            _productsComboBox.FormattingEnabled = true;
            _productsComboBox.Location = new Point(220, 598);
            _productsComboBox.Name = "_productsComboBox";
            _productsComboBox.Size = new Size(205, 23);
            _productsComboBox.TabIndex = 8;
            _productsComboBox.SelectedIndexChanged += ProductsComboBox_SelectedIndexChanged;
            // 
            // _productTypesComboBox
            // 
            _productTypesComboBox.FlatStyle = FlatStyle.Flat;
            _productTypesComboBox.FormattingEnabled = true;
            _productTypesComboBox.Location = new Point(220, 555);
            _productTypesComboBox.Margin = new Padding(3, 2, 3, 2);
            _productTypesComboBox.Name = "_productTypesComboBox";
            _productTypesComboBox.Size = new Size(205, 23);
            _productTypesComboBox.TabIndex = 16;
            _productTypesComboBox.SelectedIndexChanged += ProductTypesComboBox_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 18;
            label2.Text = "Shopping Lists";
            // 
            // _shoppingListsListView
            // 
            _shoppingListsListView.Location = new Point(9, 32);
            _shoppingListsListView.Name = "_shoppingListsListView";
            _shoppingListsListView.Size = new Size(205, 617);
            _shoppingListsListView.TabIndex = 19;
            _shoppingListsListView.UseCompatibleStateImageBehavior = false;
            _shoppingListsListView.SelectedIndexChanged += ShoppingListsListView_SelectedIndexChanged;
            // 
            // _shoppingListNameLabel
            // 
            _shoppingListNameLabel.AutoSize = true;
            _shoppingListNameLabel.Location = new Point(220, 32);
            _shoppingListNameLabel.Name = "_shoppingListNameLabel";
            _shoppingListNameLabel.Size = new Size(129, 15);
            _shoppingListNameLabel.TabIndex = 20;
            _shoppingListNameLabel.Text = "Weekly Shop - May W1";
            // 
            // _closeListButton
            // 
            _closeListButton.Location = new Point(460, 32);
            _closeListButton.Name = "_closeListButton";
            _closeListButton.Size = new Size(75, 23);
            _closeListButton.TabIndex = 21;
            _closeListButton.Text = "Close List";
            _closeListButton.UseVisualStyleBackColor = true;
            _closeListButton.Click += CloseListButton_Click;
            // 
            // _listCreatedAtLabel
            // 
            _listCreatedAtLabel.AutoSize = true;
            _listCreatedAtLabel.Location = new Point(220, 57);
            _listCreatedAtLabel.Name = "_listCreatedAtLabel";
            _listCreatedAtLabel.Size = new Size(112, 15);
            _listCreatedAtLabel.TabIndex = 22;
            _listCreatedAtLabel.Text = "Created: 05/05/2026";
            // 
            // _listStatusLabel
            // 
            _listStatusLabel.AutoSize = true;
            _listStatusLabel.Location = new Point(460, 58);
            _listStatusLabel.Name = "_listStatusLabel";
            _listStatusLabel.Size = new Size(74, 15);
            _listStatusLabel.TabIndex = 23;
            _listStatusLabel.Text = "Status: Open";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(220, 78);
            label1.Name = "label1";
            label1.Size = new Size(102, 20);
            label1.TabIndex = 24;
            label1.Text = "Planned Items";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(220, 307);
            label3.Name = "label3";
            label3.Size = new Size(121, 20);
            label3.TabIndex = 25;
            label3.Text = "Unplanned Items";
            // 
            // _plannedItemsPanel
            // 
            _plannedItemsPanel.Location = new Point(220, 104);
            _plannedItemsPanel.Name = "_plannedItemsPanel";
            _plannedItemsPanel.Size = new Size(630, 200);
            _plannedItemsPanel.TabIndex = 26;
            // 
            // _unplannedItemsPanel
            // 
            _unplannedItemsPanel.Location = new Point(220, 330);
            _unplannedItemsPanel.Name = "_unplannedItemsPanel";
            _unplannedItemsPanel.Size = new Size(630, 200);
            _unplannedItemsPanel.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(220, 580);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 28;
            label4.Text = "Product";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(220, 538);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 29;
            label5.Text = "Type";
            // 
            // _priceUpDown
            // 
            _priceUpDown.Location = new Point(431, 554);
            _priceUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            _priceUpDown.Name = "_priceUpDown";
            _priceUpDown.Size = new Size(120, 23);
            _priceUpDown.TabIndex = 30;
            _priceUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // _quantityUpDown
            // 
            _quantityUpDown.Location = new Point(431, 599);
            _quantityUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            _quantityUpDown.Name = "_quantityUpDown";
            _quantityUpDown.Size = new Size(120, 23);
            _quantityUpDown.TabIndex = 31;
            _quantityUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(431, 538);
            label6.Name = "label6";
            label6.Size = new Size(33, 15);
            label6.TabIndex = 32;
            label6.Text = "Price";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(431, 580);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 33;
            label7.Text = "Quantity";
            // 
            // _addItemButton
            // 
            _addItemButton.Location = new Point(775, 551);
            _addItemButton.Name = "_addItemButton";
            _addItemButton.Size = new Size(75, 70);
            _addItemButton.TabIndex = 34;
            _addItemButton.Text = "Add Item";
            _addItemButton.UseVisualStyleBackColor = true;
            _addItemButton.Click += AddItemButton_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(648, 538);
            label8.Name = "label8";
            label8.Size = new Size(38, 15);
            label8.TabIndex = 35;
            label8.Text = "Notes";
            // 
            // _notesTextBox
            // 
            _notesTextBox.Location = new Point(648, 552);
            _notesTextBox.Multiline = true;
            _notesTextBox.Name = "_notesTextBox";
            _notesTextBox.Size = new Size(121, 69);
            _notesTextBox.TabIndex = 36;
            // 
            // _listCompletionProgressBar
            // 
            _listCompletionProgressBar.Location = new Point(328, 78);
            _listCompletionProgressBar.Name = "_listCompletionProgressBar";
            _listCompletionProgressBar.Size = new Size(522, 23);
            _listCompletionProgressBar.TabIndex = 37;
            // 
            // _pricePerUnitLabel
            // 
            _pricePerUnitLabel.AutoSize = true;
            _pricePerUnitLabel.Location = new Point(571, 558);
            _pricePerUnitLabel.Name = "_pricePerUnitLabel";
            _pricePerUnitLabel.Size = new Size(29, 15);
            _pricePerUnitLabel.TabIndex = 38;
            _pricePerUnitLabel.Text = "/ Kg";
            // 
            // _unitLabel
            // 
            _unitLabel.AutoSize = true;
            _unitLabel.Location = new Point(571, 601);
            _unitLabel.Name = "_unitLabel";
            _unitLabel.Size = new Size(21, 15);
            _unitLabel.TabIndex = 39;
            _unitLabel.Text = "Kg";
            // 
            // _shopModeCheckBox
            // 
            _shopModeCheckBox.AutoSize = true;
            _shopModeCheckBox.Location = new Point(687, 28);
            _shopModeCheckBox.Name = "_shopModeCheckBox";
            _shopModeCheckBox.Size = new Size(83, 19);
            _shopModeCheckBox.TabIndex = 40;
            _shopModeCheckBox.Text = "Plan Mode";
            _shopModeCheckBox.UseVisualStyleBackColor = true;
            _shopModeCheckBox.CheckedChanged += ShopModeCheckBox_CheckedChanged;
            // 
            // ShoppingListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 661);
            Controls.Add(_shopModeCheckBox);
            Controls.Add(_unitLabel);
            Controls.Add(_pricePerUnitLabel);
            Controls.Add(_listCompletionProgressBar);
            Controls.Add(_notesTextBox);
            Controls.Add(label8);
            Controls.Add(_addItemButton);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(_quantityUpDown);
            Controls.Add(_priceUpDown);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(_unplannedItemsPanel);
            Controls.Add(_plannedItemsPanel);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(_listStatusLabel);
            Controls.Add(_listCreatedAtLabel);
            Controls.Add(_closeListButton);
            Controls.Add(_shoppingListNameLabel);
            Controls.Add(_shoppingListsListView);
            Controls.Add(label2);
            Controls.Add(_productTypesComboBox);
            Controls.Add(_productsComboBox);
            Name = "ShoppingListForm";
            Text = "Shopping Lists";
            ((System.ComponentModel.ISupportInitialize)_priceUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_quantityUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox _productsComboBox;
        private ComboBox _productTypesComboBox;
        private Label label2;
        private ListView _shoppingListsListView;
        private Label _shoppingListNameLabel;
        private Button _closeListButton;
        private Label _listCreatedAtLabel;
        private Label _listStatusLabel;
        private Label label1;
        private Label label3;
        private FlowLayoutPanel _plannedItemsPanel;
        private FlowLayoutPanel _unplannedItemsPanel;
        private Label label4;
        private Label label5;
        private NumericUpDown _priceUpDown;
        private NumericUpDown _quantityUpDown;
        private Label label6;
        private Label label7;
        private Button _addItemButton;
        private Label label8;
        private TextBox _notesTextBox;
        private ProgressBar _listCompletionProgressBar;
        private Label _pricePerUnitLabel;
        private Label _unitLabel;
        private CheckBox _shopModeCheckBox;
    }
}