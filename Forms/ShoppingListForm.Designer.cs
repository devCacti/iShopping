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
            _listItemsfLP = new FlowLayoutPanel();
            _productMeasuringUnitLabel = new Label();
            _productsComboBox = new ComboBox();
            _addItemToListButton = new Button();
            _itemPricePerMeasureUnitNUpDown = new NumericUpDown();
            _itemPricePerProductUnitLabel = new Label();
            _listCompletionProgressBar = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)_itemQuantityNUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_itemPricePerMeasureUnitNUpDown).BeginInit();
            SuspendLayout();
            // 
            // _newAndSaveListButton
            // 
            _newAndSaveListButton.FlatStyle = FlatStyle.Flat;
            _newAndSaveListButton.Location = new Point(356, 12);
            _newAndSaveListButton.Name = "_newAndSaveListButton";
            _newAndSaveListButton.Size = new Size(75, 23);
            _newAndSaveListButton.TabIndex = 0;
            _newAndSaveListButton.Text = "New List";
            _newAndSaveListButton.UseVisualStyleBackColor = true;
            _newAndSaveListButton.Click += NewAndSaveListButton_Click;
            // 
            // _shoppingListsComboBox
            // 
            _shoppingListsComboBox.FlatStyle = FlatStyle.Flat;
            _shoppingListsComboBox.FormattingEnabled = true;
            _shoppingListsComboBox.Location = new Point(12, 12);
            _shoppingListsComboBox.Name = "_shoppingListsComboBox";
            _shoppingListsComboBox.Size = new Size(338, 23);
            _shoppingListsComboBox.TabIndex = 1;
            _shoppingListsComboBox.Text = "Shopping Lists";
            _shoppingListsComboBox.SelectedIndexChanged += ShoppingListsComboBox_IndexChanged;
            _shoppingListsComboBox.TextChanged += ShoppingListsComboBox_TextChanged;
            // 
            // _itemQuantityNUpDown
            // 
            _itemQuantityNUpDown.Location = new Point(165, 414);
            _itemQuantityNUpDown.Name = "_itemQuantityNUpDown";
            _itemQuantityNUpDown.Size = new Size(44, 23);
            _itemQuantityNUpDown.TabIndex = 5;
            // 
            // _listItemsfLP
            // 
            _listItemsfLP.AutoScroll = true;
            _listItemsfLP.FlowDirection = FlowDirection.TopDown;
            _listItemsfLP.Location = new Point(12, 57);
            _listItemsfLP.Name = "_listItemsfLP";
            _listItemsfLP.Size = new Size(419, 352);
            _listItemsfLP.TabIndex = 6;
            // 
            // _productMeasuringUnitLabel
            // 
            _productMeasuringUnitLabel.AutoSize = true;
            _productMeasuringUnitLabel.Location = new Point(215, 417);
            _productMeasuringUnitLabel.Name = "_productMeasuringUnitLabel";
            _productMeasuringUnitLabel.Size = new Size(21, 15);
            _productMeasuringUnitLabel.TabIndex = 7;
            _productMeasuringUnitLabel.Text = "Kg";
            // 
            // _productsComboBox
            // 
            _productsComboBox.FlatStyle = FlatStyle.Flat;
            _productsComboBox.FormattingEnabled = true;
            _productsComboBox.Location = new Point(12, 414);
            _productsComboBox.Name = "_productsComboBox";
            _productsComboBox.Size = new Size(147, 23);
            _productsComboBox.TabIndex = 8;
            _productsComboBox.SelectedIndexChanged += ProductsComboBox_SelectedIndexChanged;
            // 
            // _addItemToListButton
            // 
            _addItemToListButton.FlatStyle = FlatStyle.Flat;
            _addItemToListButton.Location = new Point(379, 414);
            _addItemToListButton.Name = "_addItemToListButton";
            _addItemToListButton.Size = new Size(52, 23);
            _addItemToListButton.TabIndex = 9;
            _addItemToListButton.Text = "Add";
            _addItemToListButton.UseVisualStyleBackColor = true;
            _addItemToListButton.Click += AddItemButton_Click;
            // 
            // _itemPricePerMeasureUnitNUpDown
            // 
            _itemPricePerMeasureUnitNUpDown.Location = new Point(257, 414);
            _itemPricePerMeasureUnitNUpDown.Name = "_itemPricePerMeasureUnitNUpDown";
            _itemPricePerMeasureUnitNUpDown.Size = new Size(59, 23);
            _itemPricePerMeasureUnitNUpDown.TabIndex = 10;
            // 
            // _itemPricePerProductUnitLabel
            // 
            _itemPricePerProductUnitLabel.AutoSize = true;
            _itemPricePerProductUnitLabel.Location = new Point(322, 418);
            _itemPricePerProductUnitLabel.Name = "_itemPricePerProductUnitLabel";
            _itemPricePerProductUnitLabel.Size = new Size(38, 15);
            _itemPricePerProductUnitLabel.TabIndex = 11;
            _itemPricePerProductUnitLabel.Text = "€ / Kg";
            // 
            // _listCompletionProgressBar
            // 
            _listCompletionProgressBar.Enabled = false;
            _listCompletionProgressBar.Location = new Point(12, 41);
            _listCompletionProgressBar.MarqueeAnimationSpeed = 0;
            _listCompletionProgressBar.Name = "_listCompletionProgressBar";
            _listCompletionProgressBar.Size = new Size(419, 10);
            _listCompletionProgressBar.TabIndex = 13;
            _listCompletionProgressBar.Value = 50;
            // 
            // ShoppingListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(443, 450);
            Controls.Add(_listCompletionProgressBar);
            Controls.Add(_itemPricePerProductUnitLabel);
            Controls.Add(_itemPricePerMeasureUnitNUpDown);
            Controls.Add(_addItemToListButton);
            Controls.Add(_productsComboBox);
            Controls.Add(_productMeasuringUnitLabel);
            Controls.Add(_listItemsfLP);
            Controls.Add(_itemQuantityNUpDown);
            Controls.Add(_shoppingListsComboBox);
            Controls.Add(_newAndSaveListButton);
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
        private FlowLayoutPanel _listItemsfLP;
        private Label _productMeasuringUnitLabel;
        private ComboBox _productsComboBox;
        private Button _addItemToListButton;
        private NumericUpDown _itemPricePerMeasureUnitNUpDown;
        private Label _itemPricePerProductUnitLabel;
        private ProgressBar _listCompletionProgressBar;
    }
}