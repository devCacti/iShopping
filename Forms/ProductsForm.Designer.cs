namespace iShopping.Forms
{
    partial class ProductsForm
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
            _products = new DataGridView();
            _newButton = new Button();
            _editButton = new Button();
            _saveButton = new Button();
            _deleteButton = new Button();
            _nameTextBox = new TextBox();
            _productTypeComboBox = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            _filterComboBox = new ComboBox();
            label3 = new Label();
            _productTypesButton = new Button();
            label4 = new Label();
            _measuringUnitTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)_products).BeginInit();
            SuspendLayout();
            // 
            // _products
            // 
            _products.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _products.Location = new Point(11, 12);
            _products.Margin = new Padding(3, 2, 3, 2);
            _products.Name = "_products";
            _products.RowHeadersWidth = 51;
            _products.Size = new Size(576, 355);
            _products.TabIndex = 0;
            // 
            // _newButton
            // 
            _newButton.Location = new Point(594, 244);
            _newButton.Margin = new Padding(3, 2, 3, 2);
            _newButton.Name = "_newButton";
            _newButton.Size = new Size(94, 30);
            _newButton.TabIndex = 1;
            _newButton.Text = "Novo";
            _newButton.UseVisualStyleBackColor = true;
            // 
            // _editButton
            // 
            _editButton.Location = new Point(594, 280);
            _editButton.Margin = new Padding(3, 2, 3, 2);
            _editButton.Name = "_editButton";
            _editButton.Size = new Size(94, 30);
            _editButton.TabIndex = 2;
            _editButton.Text = "Editar";
            _editButton.UseVisualStyleBackColor = true;
            // 
            // _saveButton
            // 
            _saveButton.Location = new Point(694, 244);
            _saveButton.Margin = new Padding(3, 2, 3, 2);
            _saveButton.Name = "_saveButton";
            _saveButton.Size = new Size(94, 30);
            _saveButton.TabIndex = 3;
            _saveButton.Text = "Guardar";
            _saveButton.UseVisualStyleBackColor = true;
            // 
            // _deleteButton
            // 
            _deleteButton.Location = new Point(694, 280);
            _deleteButton.Margin = new Padding(3, 2, 3, 2);
            _deleteButton.Name = "_deleteButton";
            _deleteButton.Size = new Size(94, 30);
            _deleteButton.TabIndex = 4;
            _deleteButton.Text = "Eliminar";
            _deleteButton.UseVisualStyleBackColor = true;
            // 
            // _nameTextBox
            // 
            _nameTextBox.Location = new Point(594, 34);
            _nameTextBox.Margin = new Padding(3, 2, 3, 2);
            _nameTextBox.Name = "_nameTextBox";
            _nameTextBox.Size = new Size(194, 27);
            _nameTextBox.TabIndex = 5;
            // 
            // _productTypeComboBox
            // 
            _productTypeComboBox.FormattingEnabled = true;
            _productTypeComboBox.Location = new Point(594, 162);
            _productTypeComboBox.Margin = new Padding(3, 2, 3, 2);
            _productTypeComboBox.Name = "_productTypeComboBox";
            _productTypeComboBox.Size = new Size(194, 28);
            _productTypeComboBox.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(594, 12);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 7;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(594, 140);
            label2.Name = "label2";
            label2.Size = new Size(117, 20);
            label2.TabIndex = 8;
            label2.Text = "Tipo de Produto";
            // 
            // _filterComboBox
            // 
            _filterComboBox.FormattingEnabled = true;
            _filterComboBox.Location = new Point(594, 339);
            _filterComboBox.Margin = new Padding(3, 2, 3, 2);
            _filterComboBox.Name = "_filterComboBox";
            _filterComboBox.Size = new Size(193, 28);
            _filterComboBox.TabIndex = 9;
            _filterComboBox.SelectedIndexChanged += FilterComboBox_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(594, 317);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 10;
            label3.Text = "Filtro";
            // 
            // _productTypesButton
            // 
            _productTypesButton.Location = new Point(594, 196);
            _productTypesButton.Margin = new Padding(3, 4, 3, 4);
            _productTypesButton.Name = "_productTypesButton";
            _productTypesButton.Size = new Size(194, 30);
            _productTypesButton.TabIndex = 11;
            _productTypesButton.Text = "Editar Tipos de Produtos";
            _productTypesButton.UseVisualStyleBackColor = true;
            _productTypesButton.Click += ProductTypesButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(594, 78);
            label4.Name = "label4";
            label4.Size = new Size(141, 20);
            label4.TabIndex = 13;
            label4.Text = "Unidade de Medida";
            // 
            // _measuringUnitTextBox
            // 
            _measuringUnitTextBox.Enabled = false;
            _measuringUnitTextBox.Location = new Point(594, 100);
            _measuringUnitTextBox.Margin = new Padding(3, 2, 3, 2);
            _measuringUnitTextBox.Name = "_measuringUnitTextBox";
            _measuringUnitTextBox.PlaceholderText = "(To be Implemented)";
            _measuringUnitTextBox.Size = new Size(194, 27);
            _measuringUnitTextBox.TabIndex = 14;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 378);
            Controls.Add(_measuringUnitTextBox);
            Controls.Add(label4);
            Controls.Add(_productTypesButton);
            Controls.Add(label3);
            Controls.Add(_filterComboBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(_productTypeComboBox);
            Controls.Add(_nameTextBox);
            Controls.Add(_deleteButton);
            Controls.Add(_saveButton);
            Controls.Add(_editButton);
            Controls.Add(_newButton);
            Controls.Add(_products);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ProductsForm";
            Text = "Produtos";
            FormClosed += ProductsForm_FormClosed;
            ((System.ComponentModel.ISupportInitialize)_products).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView _products;
        private Button _newButton;
        private Button _editButton;
        private Button _saveButton;
        private Button _deleteButton;
        private TextBox _nameTextBox;
        private ComboBox _productTypeComboBox;
        private Label label1;
        private Label label2;
        private ComboBox _filterComboBox;
        private Label label3;
        private Button _productTypesButton;
        private Label label4;
        private TextBox _measuringUnitTextBox;
    }
}