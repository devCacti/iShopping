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
            _checkBox = new CheckBox();
            _quantityLabel = new Label();
            _removeButton = new Button();
            _priceLabel = new Label();
            _nameLabel = new Label();
            SuspendLayout();
            // 
            // _checkBox
            // 
            _checkBox.AutoSize = true;
            _checkBox.Location = new Point(10, 8);
            _checkBox.Name = "_checkBox";
            _checkBox.Size = new Size(15, 14);
            _checkBox.TabIndex = 0;
            _checkBox.UseVisualStyleBackColor = true;
            _checkBox.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // _quantityLabel
            // 
            _quantityLabel.AutoSize = true;
            _quantityLabel.Location = new Point(198, 7);
            _quantityLabel.Name = "_quantityLabel";
            _quantityLabel.Size = new Size(30, 15);
            _quantityLabel.TabIndex = 1;
            _quantityLabel.Text = "1 Kg";
            // 
            // _removeButton
            // 
            _removeButton.FlatStyle = FlatStyle.Flat;
            _removeButton.Location = new Point(356, 3);
            _removeButton.Name = "_removeButton";
            _removeButton.Size = new Size(75, 23);
            _removeButton.TabIndex = 2;
            _removeButton.Text = "Remove";
            _removeButton.UseVisualStyleBackColor = true;
            _removeButton.Click += RemoveButton_Click;
            // 
            // _priceLabel
            // 
            _priceLabel.AutoSize = true;
            _priceLabel.Location = new Point(282, 7);
            _priceLabel.Name = "_priceLabel";
            _priceLabel.RightToLeft = RightToLeft.Yes;
            _priceLabel.Size = new Size(34, 15);
            _priceLabel.TabIndex = 3;
            _priceLabel.Text = "1,99€";
            _priceLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _nameLabel
            // 
            _nameLabel.AutoSize = true;
            _nameLabel.Location = new Point(39, 7);
            _nameLabel.Name = "_nameLabel";
            _nameLabel.Size = new Size(66, 15);
            _nameLabel.TabIndex = 4;
            _nameLabel.Text = "Item Name";
            // 
            // ProductItemControlV2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(_nameLabel);
            Controls.Add(_priceLabel);
            Controls.Add(_removeButton);
            Controls.Add(_quantityLabel);
            Controls.Add(_checkBox);
            Name = "ProductItemControlV2";
            Size = new Size(435, 29);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox _checkBox;
        private Label _quantityLabel;
        private Button _removeButton;
        private Label _priceLabel;
        private Label _nameLabel;
    }
}
