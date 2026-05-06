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
            _itemTypesButton = new Button();
            SuspendLayout();
            // 
            // _itemTypesButton
            // 
            _itemTypesButton.Location = new Point(12, 12);
            _itemTypesButton.Name = "_itemTypesButton";
            _itemTypesButton.Size = new Size(94, 29);
            _itemTypesButton.TabIndex = 0;
            _itemTypesButton.Text = "Item Types";
            _itemTypesButton.UseVisualStyleBackColor = true;
            _itemTypesButton.Click += ItemTypesButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(_itemTypesButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            ResumeLayout(false);
        }

        #endregion

        private Button _itemTypesButton;
    }
}