namespace iShopping.Forms
{
    partial class ProductTypesForm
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
            _productTypes = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            _nameTextBox = new TextBox();
            _descriptionTextBox = new TextBox();
            _newButton = new Button();
            _saveButton = new Button();
            _editButton = new Button();
            _deleteButton = new Button();
            ((System.ComponentModel.ISupportInitialize)_productTypes).BeginInit();
            SuspendLayout();
            // 
            // _productTypes
            // 
            _productTypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _productTypes.Location = new Point(12, 12);
            _productTypes.Name = "_productTypes";
            _productTypes.RowHeadersWidth = 51;
            _productTypes.Size = new Size(548, 274);
            _productTypes.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(566, 12);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 1;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(566, 65);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 2;
            label2.Text = "Descrição";
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(566, 35);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(222, 27);
            _nameTextBox.TabIndex = 3;
            // 
            // _descriptionTextBox
            // 
            _descriptionTextBox.Location = new Point(566, 88);
            _descriptionTextBox.Multiline = true;
            _descriptionTextBox.Name = "_descriptionTextBox";
            _descriptionTextBox.Size = new Size(222, 198);
            _descriptionTextBox.TabIndex = 4;
            // 
            // _newButton
            // 
            _newButton.Location = new Point(12, 292);
            _newButton.Name = "_newButton";
            _newButton.Size = new Size(94, 29);
            _newButton.TabIndex = 5;
            _newButton.Text = "Novo";
            _newButton.UseVisualStyleBackColor = true;
            // 
            // _saveButton
            // 
            _saveButton.Location = new Point(112, 292);
            _saveButton.Name = "_saveButton";
            _saveButton.Size = new Size(94, 29);
            _saveButton.TabIndex = 6;
            _saveButton.Text = "Guardar";
            _saveButton.UseVisualStyleBackColor = true;
            // 
            // _editButton
            // 
            _editButton.Location = new Point(212, 292);
            _editButton.Name = "_editButton";
            _editButton.Size = new Size(94, 29);
            _editButton.TabIndex = 7;
            _editButton.Text = "Editar";
            _editButton.UseVisualStyleBackColor = true;
            // 
            // _deleteButton
            // 
            _deleteButton.Location = new Point(312, 292);
            _deleteButton.Name = "_deleteButton";
            _deleteButton.Size = new Size(94, 29);
            _deleteButton.TabIndex = 8;
            _deleteButton.Text = "Eliminar";
            _deleteButton.UseVisualStyleBackColor = true;
            // 
            // ProductTypesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 351);
            Controls.Add(_deleteButton);
            Controls.Add(_editButton);
            Controls.Add(_saveButton);
            Controls.Add(_newButton);
            Controls.Add(_descriptionTextBox);
            Controls.Add(_nameTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(_productTypes);
            Name = "ProductTypesForm";
            Text = "Tipos de Produtos";
            FormClosing += ProductTypesForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)_productTypes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView _productTypes;
        private Label label1;
        private Label label2;
        private TextBox _nameTextBox;
        private TextBox _descriptionTextBox;
        private Button _newButton;
        private Button _saveButton;
        private Button _editButton;
        private Button _deleteButton;
    }
}