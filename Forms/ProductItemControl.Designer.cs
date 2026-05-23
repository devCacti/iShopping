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
            _productNameCheckBox.Location = new Point(3, 8);
            _productNameCheckBox.Margin = new Padding(3, 4, 3, 4);
            _productNameCheckBox.Name = "_productNameCheckBox";
            _productNameCheckBox.Size = new Size(126, 24);
            _productNameCheckBox.TabIndex = 0;
            _productNameCheckBox.Text = "Product Name";
            _productNameCheckBox.UseVisualStyleBackColor = true;
            _productNameCheckBox.CheckedChanged += ProductNameCheckBox_CheckedChanged;
            // 
            // _productQuantityAndUnitLabel
            // 
            _productQuantityAndUnitLabel.AutoSize = true;
            _productQuantityAndUnitLabel.Location = new Point(226, 9);
            _productQuantityAndUnitLabel.Name = "_productQuantityAndUnitLabel";
            _productQuantityAndUnitLabel.Size = new Size(55, 20);
            _productQuantityAndUnitLabel.TabIndex = 1;
            _productQuantityAndUnitLabel.Text = "500 Kg";
            // 
            // _deleteItemButton
            // 
            _deleteItemButton.FlatStyle = FlatStyle.Flat;
            _deleteItemButton.Location = new Point(411, 4);
            _deleteItemButton.Margin = new Padding(3, 4, 3, 4);
            _deleteItemButton.Name = "_deleteItemButton";
            _deleteItemButton.Size = new Size(63, 31);
            _deleteItemButton.TabIndex = 2;
            _deleteItemButton.Text = "Delete";
            _deleteItemButton.UseVisualStyleBackColor = true;
            _deleteItemButton.Click += DeleteItemButton_Click;
            // 
            // _itemPriceLabel
            // 
            _itemPriceLabel.AutoSize = true;
            _itemPriceLabel.Location = new Point(322, 9);
            _itemPriceLabel.Name = "_itemPriceLabel";
            _itemPriceLabel.RightToLeft = RightToLeft.Yes;
            _itemPriceLabel.Size = new Size(71, 20);
            _itemPriceLabel.TabIndex = 3;
            _itemPriceLabel.Text = "9.999,99€";
            _itemPriceLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ProductItemControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(_itemPriceLabel);
            Controls.Add(_deleteItemButton);
            Controls.Add(_productQuantityAndUnitLabel);
            Controls.Add(_productNameCheckBox);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ProductItemControl";
            Size = new Size(482, 39);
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
