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
            _listNameTextBox = new TextBox();
            label9 = new Label();
            _updateListButton = new Button();
            _addListButton = new Button();
            _closedByLabel = new Label();
            _closedAtLabel = new Label();
            _monthlySpentLabel = new Label();
            _spentAmountLabel = new Label();
            _budgetLeftLabel = new Label();
            _exportButton = new Button();
            ((System.ComponentModel.ISupportInitialize)_priceUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_quantityUpDown).BeginInit();
            SuspendLayout();
            // 
            // _productsComboBox
            // 
            _productsComboBox.FlatStyle = FlatStyle.Flat;
            _productsComboBox.FormattingEnabled = true;
            _productsComboBox.Location = new Point(251, 797);
            _productsComboBox.Margin = new Padding(3, 4, 3, 4);
            _productsComboBox.Name = "_productsComboBox";
            _productsComboBox.Size = new Size(234, 28);
            _productsComboBox.TabIndex = 8;
            _productsComboBox.SelectedIndexChanged += ProductsComboBox_SelectedIndexChanged;
            // 
            // _productTypesComboBox
            // 
            _productTypesComboBox.FlatStyle = FlatStyle.Flat;
            _productTypesComboBox.FormattingEnabled = true;
            _productTypesComboBox.Location = new Point(251, 740);
            _productTypesComboBox.Name = "_productTypesComboBox";
            _productTypesComboBox.Size = new Size(234, 28);
            _productTypesComboBox.TabIndex = 16;
            _productTypesComboBox.SelectedIndexChanged += ProductTypesComboBox_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(14, 12);
            label2.Name = "label2";
            label2.Size = new Size(129, 20);
            label2.TabIndex = 18;
            label2.Text = "Listas de Compras";
            // 
            // _shoppingListsListView
            // 
            _shoppingListsListView.Location = new Point(10, 43);
            _shoppingListsListView.Margin = new Padding(3, 4, 3, 4);
            _shoppingListsListView.Name = "_shoppingListsListView";
            _shoppingListsListView.Size = new Size(234, 664);
            _shoppingListsListView.TabIndex = 19;
            _shoppingListsListView.UseCompatibleStateImageBehavior = false;
            _shoppingListsListView.SelectedIndexChanged += ShoppingListsListView_SelectedIndexChanged;
            // 
            // _shoppingListNameLabel
            // 
            _shoppingListNameLabel.AutoSize = true;
            _shoppingListNameLabel.Location = new Point(251, 7);
            _shoppingListNameLabel.Name = "_shoppingListNameLabel";
            _shoppingListNameLabel.Size = new Size(191, 20);
            _shoppingListNameLabel.TabIndex = 20;
            _shoppingListNameLabel.Text = "Compra Semanal - Maio S1";
            // 
            // _closeListButton
            // 
            _closeListButton.Location = new Point(448, 7);
            _closeListButton.Margin = new Padding(3, 4, 3, 4);
            _closeListButton.Name = "_closeListButton";
            _closeListButton.Size = new Size(104, 31);
            _closeListButton.TabIndex = 21;
            _closeListButton.Text = "Fechar Lista";
            _closeListButton.UseVisualStyleBackColor = true;
            _closeListButton.Click += CloseListButton_Click;
            // 
            // _listCreatedAtLabel
            // 
            _listCreatedAtLabel.AutoSize = true;
            _listCreatedAtLabel.Location = new Point(251, 40);
            _listCreatedAtLabel.Name = "_listCreatedAtLabel";
            _listCreatedAtLabel.Size = new Size(135, 20);
            _listCreatedAtLabel.TabIndex = 22;
            _listCreatedAtLabel.Text = "Criada: 05/05/2026";
            // 
            // _listStatusLabel
            // 
            _listStatusLabel.AutoSize = true;
            _listStatusLabel.Location = new Point(448, 42);
            _listStatusLabel.Name = "_listStatusLabel";
            _listStatusLabel.Size = new Size(101, 20);
            _listStatusLabel.TabIndex = 23;
            _listStatusLabel.Text = "Status: Aberta";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(251, 104);
            label1.Name = "label1";
            label1.Size = new Size(149, 25);
            label1.TabIndex = 24;
            label1.Text = "Items Planeados";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(251, 409);
            label3.Name = "label3";
            label3.Size = new Size(186, 25);
            label3.TabIndex = 25;
            label3.Text = "Items não planeados";
            // 
            // _plannedItemsPanel
            // 
            _plannedItemsPanel.AutoScroll = true;
            _plannedItemsPanel.Location = new Point(251, 139);
            _plannedItemsPanel.Margin = new Padding(3, 4, 3, 4);
            _plannedItemsPanel.Name = "_plannedItemsPanel";
            _plannedItemsPanel.Size = new Size(720, 267);
            _plannedItemsPanel.TabIndex = 26;
            // 
            // _unplannedItemsPanel
            // 
            _unplannedItemsPanel.Location = new Point(251, 440);
            _unplannedItemsPanel.Margin = new Padding(3, 4, 3, 4);
            _unplannedItemsPanel.Name = "_unplannedItemsPanel";
            _unplannedItemsPanel.Size = new Size(720, 267);
            _unplannedItemsPanel.TabIndex = 27;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(251, 773);
            label4.Name = "label4";
            label4.Size = new Size(62, 20);
            label4.TabIndex = 28;
            label4.Text = "Produto";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(251, 717);
            label5.Name = "label5";
            label5.Size = new Size(117, 20);
            label5.TabIndex = 29;
            label5.Text = "Tipo de Produto";
            // 
            // _priceUpDown
            // 
            _priceUpDown.Location = new Point(493, 739);
            _priceUpDown.Margin = new Padding(3, 4, 3, 4);
            _priceUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            _priceUpDown.Name = "_priceUpDown";
            _priceUpDown.Size = new Size(137, 27);
            _priceUpDown.TabIndex = 30;
            _priceUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // _quantityUpDown
            // 
            _quantityUpDown.Location = new Point(493, 799);
            _quantityUpDown.Margin = new Padding(3, 4, 3, 4);
            _quantityUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            _quantityUpDown.Name = "_quantityUpDown";
            _quantityUpDown.Size = new Size(137, 27);
            _quantityUpDown.TabIndex = 31;
            _quantityUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(493, 717);
            label6.Name = "label6";
            label6.Size = new Size(153, 20);
            label6.TabIndex = 32;
            label6.Text = "Preço por quantidade";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(493, 773);
            label7.Name = "label7";
            label7.Size = new Size(87, 20);
            label7.TabIndex = 33;
            label7.Text = "Quantidade";
            // 
            // _addItemButton
            // 
            _addItemButton.Location = new Point(886, 735);
            _addItemButton.Margin = new Padding(3, 4, 3, 4);
            _addItemButton.Name = "_addItemButton";
            _addItemButton.Size = new Size(86, 93);
            _addItemButton.TabIndex = 34;
            _addItemButton.Text = "Adicionar Item";
            _addItemButton.UseVisualStyleBackColor = true;
            _addItemButton.Click += AddItemButton_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(741, 717);
            label8.Name = "label8";
            label8.Size = new Size(48, 20);
            label8.TabIndex = 35;
            label8.Text = "Notas";
            // 
            // _notesTextBox
            // 
            _notesTextBox.Location = new Point(741, 736);
            _notesTextBox.Margin = new Padding(3, 4, 3, 4);
            _notesTextBox.Multiline = true;
            _notesTextBox.Name = "_notesTextBox";
            _notesTextBox.Size = new Size(138, 91);
            _notesTextBox.TabIndex = 36;
            // 
            // _listCompletionProgressBar
            // 
            _listCompletionProgressBar.Location = new Point(425, 104);
            _listCompletionProgressBar.Margin = new Padding(3, 4, 3, 4);
            _listCompletionProgressBar.Name = "_listCompletionProgressBar";
            _listCompletionProgressBar.Size = new Size(547, 31);
            _listCompletionProgressBar.TabIndex = 37;
            // 
            // _pricePerUnitLabel
            // 
            _pricePerUnitLabel.AutoSize = true;
            _pricePerUnitLabel.Location = new Point(653, 744);
            _pricePerUnitLabel.Name = "_pricePerUnitLabel";
            _pricePerUnitLabel.Size = new Size(37, 20);
            _pricePerUnitLabel.TabIndex = 38;
            _pricePerUnitLabel.Text = "/ Kg";
            // 
            // _unitLabel
            // 
            _unitLabel.AutoSize = true;
            _unitLabel.Location = new Point(653, 801);
            _unitLabel.Name = "_unitLabel";
            _unitLabel.Size = new Size(27, 20);
            _unitLabel.TabIndex = 39;
            _unitLabel.Text = "Kg";
            // 
            // _shopModeCheckBox
            // 
            _shopModeCheckBox.AutoSize = true;
            _shopModeCheckBox.Location = new Point(788, 11);
            _shopModeCheckBox.Margin = new Padding(3, 4, 3, 4);
            _shopModeCheckBox.Name = "_shopModeCheckBox";
            _shopModeCheckBox.Size = new Size(183, 24);
            _shopModeCheckBox.TabIndex = 40;
            _shopModeCheckBox.Text = "Modo de Planeamento";
            _shopModeCheckBox.UseVisualStyleBackColor = true;
            _shopModeCheckBox.CheckedChanged += ShopModeCheckBox_CheckedChanged;
            // 
            // _listNameTextBox
            // 
            _listNameTextBox.Location = new Point(10, 741);
            _listNameTextBox.Name = "_listNameTextBox";
            _listNameTextBox.Size = new Size(216, 27);
            _listNameTextBox.TabIndex = 41;
            _listNameTextBox.TextChanged += ListNameTextBox_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(10, 718);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 42;
            label9.Text = "Nome";
            // 
            // _updateListButton
            // 
            _updateListButton.Location = new Point(10, 773);
            _updateListButton.Name = "_updateListButton";
            _updateListButton.Size = new Size(111, 55);
            _updateListButton.TabIndex = 43;
            _updateListButton.Text = "Guardar";
            _updateListButton.UseVisualStyleBackColor = true;
            _updateListButton.Click += UpdateListButton_Click;
            // 
            // _addListButton
            // 
            _addListButton.Location = new Point(127, 773);
            _addListButton.Name = "_addListButton";
            _addListButton.Size = new Size(99, 55);
            _addListButton.TabIndex = 44;
            _addListButton.Text = "Adicionar";
            _addListButton.UseVisualStyleBackColor = true;
            _addListButton.Click += AddListButton_Click;
            // 
            // _closedByLabel
            // 
            _closedByLabel.AutoSize = true;
            _closedByLabel.Location = new Point(561, 12);
            _closedByLabel.Name = "_closedByLabel";
            _closedByLabel.Size = new Size(129, 20);
            _closedByLabel.TabIndex = 45;
            _closedByLabel.Text = "Fechada por: João";
            // 
            // _closedAtLabel
            // 
            _closedAtLabel.AutoSize = true;
            _closedAtLabel.Location = new Point(561, 42);
            _closedAtLabel.Name = "_closedAtLabel";
            _closedAtLabel.Size = new Size(172, 20);
            _closedAtLabel.TabIndex = 46;
            _closedAtLabel.Text = "Fechada em: 01-01-2001";
            // 
            // _monthlySpentLabel
            // 
            _monthlySpentLabel.AutoSize = true;
            _monthlySpentLabel.Location = new Point(253, 73);
            _monthlySpentLabel.Name = "_monthlySpentLabel";
            _monthlySpentLabel.Size = new Size(168, 20);
            _monthlySpentLabel.TabIndex = 47;
            _monthlySpentLabel.Text = "Orçamento: 100$/1000$";
            // 
            // _spentAmountLabel
            // 
            _spentAmountLabel.AutoSize = true;
            _spentAmountLabel.Location = new Point(674, 73);
            _spentAmountLabel.Name = "_spentAmountLabel";
            _spentAmountLabel.Size = new Size(115, 20);
            _spentAmountLabel.TabIndex = 48;
            _spentAmountLabel.Text = "Total Gasto: 14$";
            // 
            // _budgetLeftLabel
            // 
            _budgetLeftLabel.AutoSize = true;
            _budgetLeftLabel.Location = new Point(455, 73);
            _budgetLeftLabel.Name = "_budgetLeftLabel";
            _budgetLeftLabel.Size = new Size(171, 20);
            _budgetLeftLabel.TabIndex = 49;
            _budgetLeftLabel.Text = "Orçamento restante: 10$";
            // 
            // _exportButton
            // 
            _exportButton.Location = new Point(833, 43);
            _exportButton.Name = "_exportButton";
            _exportButton.Size = new Size(138, 54);
            _exportButton.TabIndex = 50;
            _exportButton.Text = "Exportar Compras";
            _exportButton.UseVisualStyleBackColor = true;
            _exportButton.Click += ExportButton_Click;
            // 
            // ShoppingListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(985, 838);
            Controls.Add(_exportButton);
            Controls.Add(_budgetLeftLabel);
            Controls.Add(_spentAmountLabel);
            Controls.Add(_monthlySpentLabel);
            Controls.Add(_closedAtLabel);
            Controls.Add(_closedByLabel);
            Controls.Add(_addListButton);
            Controls.Add(_updateListButton);
            Controls.Add(label9);
            Controls.Add(_listNameTextBox);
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
            Margin = new Padding(3, 4, 3, 4);
            Name = "ShoppingListForm";
            Text = "Listas de Compras";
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
        private TextBox _listNameTextBox;
        private Label label9;
        private Button _updateListButton;
        private Button _addListButton;
        private Label _closedByLabel;
        private Label _closedAtLabel;
        private Label _monthlySpentLabel;
        private Label _spentAmountLabel;
        private Label _budgetLeftLabel;
        private Button _exportButton;
    }
}