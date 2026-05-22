namespace iShopping.Forms
{
    partial class ProductItemControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            _productNameCheckBox = new CheckBox();
            _productQuantityAndUnitLabel = new Label();
            _deleteItemButton = new Button();
            _itemPriceLabel = new Label();
            SuspendLayout();
            // 
            // _productNameCheckBox
            // 
            _productNameCheckBox.AutoSize = true;
            _productNameCheckBox.Location = new Point(3, 6);
            _productNameCheckBox.Name = "_productNameCheckBox";
            _productNameCheckBox.Size = new Size(103, 19);
            _productNameCheckBox.TabIndex = 0;
            _productNameCheckBox.Text = "Product Name";
            _productNameCheckBox.UseVisualStyleBackColor = true;
            _productNameCheckBox.CheckedChanged += ProductNameCheckBox_CheckedChanged;
            // 
            // _productQuantityAndUnitLabel
            // 
            _productQuantityAndUnitLabel.AutoSize = true;
            _productQuantityAndUnitLabel.Location = new Point(198, 7);
            _productQuantityAndUnitLabel.Name = "_productQuantityAndUnitLabel";
            _productQuantityAndUnitLabel.Size = new Size(42, 15);
            _productQuantityAndUnitLabel.TabIndex = 1;
            _productQuantityAndUnitLabel.Text = "500 Kg";
            // 
            // _deleteItemButton
            // 
            _deleteItemButton.FlatStyle = FlatStyle.Popup;
            _deleteItemButton.Location = new Point(331, 3);
            _deleteItemButton.Name = "_deleteItemButton";
            _deleteItemButton.Size = new Size(55, 23);
            _deleteItemButton.TabIndex = 2;
            _deleteItemButton.Text = "Delete";
            _deleteItemButton.UseVisualStyleBackColor = true;
            // 
            // _itemPriceLabel
            // 
            _itemPriceLabel.AutoSize = true;
            _itemPriceLabel.Location = new Point(259, 7);
            _itemPriceLabel.Name = "_itemPriceLabel";
            _itemPriceLabel.RightToLeft = RightToLeft.Yes;
            _itemPriceLabel.Size = new Size(55, 15);
            _itemPriceLabel.TabIndex = 3;
            _itemPriceLabel.Text = "9.999,99€";
            _itemPriceLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ProductItemControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(_itemPriceLabel);
            Controls.Add(_deleteItemButton);
            Controls.Add(_productQuantityAndUnitLabel);
            Controls.Add(_productNameCheckBox);
            Name = "ProductItemControl";
            Size = new Size(389, 29);
            Load += ProductItemControl_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox _productNameCheckBox;
        private Label _productQuantityAndUnitLabel;
        private Button _deleteItemButton;
        private Label _itemPriceLabel;
    }
}
