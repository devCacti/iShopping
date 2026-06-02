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
            _newAndSaveListButton = new Button();
            _shoppingListsComboBox = new ComboBox();
            _itemQuantityNUpDown = new NumericUpDown();
            _listItemsFLP = new FlowLayoutPanel();
            _productMeasuringUnitLabel = new Label();
            _productsComboBox = new ComboBox();
            _addItemToListButton = new Button();
            _itemPricePerMeasureUnitNUpDown = new NumericUpDown();
            _itemPricePerProductUnitLabel = new Label();
            _listCompletionProgressBar = new ProgressBar();
            _shopModeCheckBox = new CheckBox();
            _closeDeleteButton = new Button();
            _productTypesComboBox = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)_itemQuantityNUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_itemPricePerMeasureUnitNUpDown).BeginInit();
            SuspendLayout();
            // 
            // _newAndSaveListButton
            // 
            _newAndSaveListButton.FlatStyle = FlatStyle.Flat;
            _newAndSaveListButton.Location = new Point(520, 20);
            _newAndSaveListButton.Margin = new Padding(4, 5, 4, 5);
            _newAndSaveListButton.Name = "_newAndSaveListButton";
            _newAndSaveListButton.Size = new Size(108, 35);
            _newAndSaveListButton.TabIndex = 0;
            _newAndSaveListButton.Text = "New List";
            _newAndSaveListButton.UseVisualStyleBackColor = true;
            _newAndSaveListButton.Click += NewAndSaveListButton_Click;
            // 
            // _shoppingListsComboBox
            // 
            _shoppingListsComboBox.FlatStyle = FlatStyle.Flat;
            _shoppingListsComboBox.FormattingEnabled = true;
            _shoppingListsComboBox.Location = new Point(156, 20);
            _shoppingListsComboBox.Margin = new Padding(4, 5, 4, 5);
            _shoppingListsComboBox.Name = "_shoppingListsComboBox";
            _shoppingListsComboBox.Size = new Size(343, 33);
            _shoppingListsComboBox.TabIndex = 1;
            _shoppingListsComboBox.Text = "Shopping Lists";
            _shoppingListsComboBox.SelectedIndexChanged += ShoppingListsComboBox_IndexChanged;
            _shoppingListsComboBox.TextChanged += ShoppingListsComboBox_TextChanged;
            // 
            // _itemQuantityNUpDown
            // 
            _itemQuantityNUpDown.DecimalPlaces = 2;
            _itemQuantityNUpDown.Location = new Point(332, 734);
            _itemQuantityNUpDown.Margin = new Padding(4, 5, 4, 5);
            _itemQuantityNUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            _itemQuantityNUpDown.Name = "_itemQuantityNUpDown";
            _itemQuantityNUpDown.Size = new Size(119, 31);
            _itemQuantityNUpDown.TabIndex = 5;
            _itemQuantityNUpDown.ThousandsSeparator = true;
            // 
            // _listItemsFLP
            // 
            _listItemsFLP.AutoScroll = true;
            _listItemsFLP.Location = new Point(-2, 164);
            _listItemsFLP.Margin = new Padding(4, 5, 4, 5);
            _listItemsFLP.Name = "_listItemsFLP";
            _listItemsFLP.Size = new Size(660, 517);
            _listItemsFLP.TabIndex = 6;
            // 
            // _productMeasuringUnitLabel
            // 
            _productMeasuringUnitLabel.AutoSize = true;
            _productMeasuringUnitLabel.Location = new Point(466, 736);
            _productMeasuringUnitLabel.Margin = new Padding(4, 0, 4, 0);
            _productMeasuringUnitLabel.Name = "_productMeasuringUnitLabel";
            _productMeasuringUnitLabel.Size = new Size(33, 25);
            _productMeasuringUnitLabel.TabIndex = 7;
            _productMeasuringUnitLabel.Text = "Kg";
            // 
            // _productsComboBox
            // 
            _productsComboBox.FlatStyle = FlatStyle.Flat;
            _productsComboBox.FormattingEnabled = true;
            _productsComboBox.Location = new Point(15, 732);
            _productsComboBox.Margin = new Padding(4, 5, 4, 5);
            _productsComboBox.Name = "_productsComboBox";
            _productsComboBox.Size = new Size(291, 33);
            _productsComboBox.TabIndex = 8;
            _productsComboBox.SelectedIndexChanged += ProductsComboBox_SelectedIndexChanged;
            // 
            // _addItemToListButton
            // 
            _addItemToListButton.FlatStyle = FlatStyle.Flat;
            _addItemToListButton.Location = new Point(541, 690);
            _addItemToListButton.Margin = new Padding(4, 5, 4, 5);
            _addItemToListButton.Name = "_addItemToListButton";
            _addItemToListButton.Size = new Size(86, 78);
            _addItemToListButton.TabIndex = 9;
            _addItemToListButton.Text = "Add";
            _addItemToListButton.UseVisualStyleBackColor = true;
            _addItemToListButton.Click += AddItemButton_Click;
            // 
            // _itemPricePerMeasureUnitNUpDown
            // 
            _itemPricePerMeasureUnitNUpDown.DecimalPlaces = 2;
            _itemPricePerMeasureUnitNUpDown.Location = new Point(332, 690);
            _itemPricePerMeasureUnitNUpDown.Margin = new Padding(4, 5, 4, 5);
            _itemPricePerMeasureUnitNUpDown.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            _itemPricePerMeasureUnitNUpDown.Name = "_itemPricePerMeasureUnitNUpDown";
            _itemPricePerMeasureUnitNUpDown.Size = new Size(119, 31);
            _itemPricePerMeasureUnitNUpDown.TabIndex = 10;
            _itemPricePerMeasureUnitNUpDown.ThousandsSeparator = true;
            // 
            // _itemPricePerProductUnitLabel
            // 
            _itemPricePerProductUnitLabel.AutoSize = true;
            _itemPricePerProductUnitLabel.Location = new Point(460, 696);
            _itemPricePerProductUnitLabel.Margin = new Padding(4, 0, 4, 0);
            _itemPricePerProductUnitLabel.Name = "_itemPricePerProductUnitLabel";
            _itemPricePerProductUnitLabel.Size = new Size(60, 25);
            _itemPricePerProductUnitLabel.TabIndex = 11;
            _itemPricePerProductUnitLabel.Text = "€ / Kg";
            // 
            // _listCompletionProgressBar
            // 
            _listCompletionProgressBar.Enabled = false;
            _listCompletionProgressBar.Location = new Point(13, 69);
            _listCompletionProgressBar.Margin = new Padding(4, 5, 4, 5);
            _listCompletionProgressBar.MarqueeAnimationSpeed = 0;
            _listCompletionProgressBar.Name = "_listCompletionProgressBar";
            _listCompletionProgressBar.Size = new Size(615, 16);
            _listCompletionProgressBar.TabIndex = 13;
            // 
            // _shopModeCheckBox
            // 
            _shopModeCheckBox.AutoSize = true;
            _shopModeCheckBox.Location = new Point(15, 22);
            _shopModeCheckBox.Margin = new Padding(4);
            _shopModeCheckBox.Name = "_shopModeCheckBox";
            _shopModeCheckBox.Size = new Size(132, 29);
            _shopModeCheckBox.TabIndex = 14;
            _shopModeCheckBox.Text = "Shop Mode";
            _shopModeCheckBox.UseVisualStyleBackColor = true;
            _shopModeCheckBox.CheckedChanged += ShopModeCheckBox_CheckedChanged;
            // 
            // _closeDeleteButton
            // 
            _closeDeleteButton.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            _closeDeleteButton.ForeColor = Color.Red;
            _closeDeleteButton.Location = new Point(184, 795);
            _closeDeleteButton.Margin = new Padding(4);
            _closeDeleteButton.Name = "_closeDeleteButton";
            _closeDeleteButton.Size = new Size(268, 38);
            _closeDeleteButton.TabIndex = 15;
            _closeDeleteButton.Text = "Close List";
            _closeDeleteButton.UseVisualStyleBackColor = true;
            // 
            // _productTypesComboBox
            // 
            _productTypesComboBox.FlatStyle = FlatStyle.Flat;
            _productTypesComboBox.FormattingEnabled = true;
            _productTypesComboBox.Location = new Point(15, 689);
            _productTypesComboBox.Margin = new Padding(4);
            _productTypesComboBox.Name = "_productTypesComboBox";
            _productTypesComboBox.Size = new Size(291, 33);
            _productTypesComboBox.TabIndex = 16;
            _productTypesComboBox.SelectedIndexChanged += ProductTypesComboBox_IndexChanged;
            // 
            // ShoppingListForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 846);
            Controls.Add(_productTypesComboBox);
            Controls.Add(_closeDeleteButton);
            Controls.Add(_shopModeCheckBox);
            Controls.Add(_listCompletionProgressBar);
            Controls.Add(_itemPricePerProductUnitLabel);
            Controls.Add(_itemPricePerMeasureUnitNUpDown);
            Controls.Add(_addItemToListButton);
            Controls.Add(_productsComboBox);
            Controls.Add(_productMeasuringUnitLabel);
            Controls.Add(_listItemsFLP);
            Controls.Add(_itemQuantityNUpDown);
            Controls.Add(_shoppingListsComboBox);
            Controls.Add(_newAndSaveListButton);
            Margin = new Padding(4, 5, 4, 5);
            Name = "ShoppingListForm";
            Text = "Shopping Lists";
            FormClosed += ShoppingListForm_FormClosed;
            Load += ShoppingListForm_Load;
            ((System.ComponentModel.ISupportInitialize)_itemQuantityNUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)_itemPricePerMeasureUnitNUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button _newAndSaveListButton;
        private ComboBox _shoppingListsComboBox;
        private NumericUpDown _itemQuantityNUpDown;
        private FlowLayoutPanel _listItemsFLP;
        private Label _productMeasuringUnitLabel;
        private ComboBox _productsComboBox;
        private Button _addItemToListButton;
        private NumericUpDown _itemPricePerMeasureUnitNUpDown;
        private Label _itemPricePerProductUnitLabel;
        private ProgressBar _listCompletionProgressBar;
        private CheckBox _shopModeCheckBox;
        private Button _closeDeleteButton;
        private ComboBox _productTypesComboBox;
    }
}