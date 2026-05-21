namespace iShopping.Forms
{
    partial class ReportsForm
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
            _tabControl = new TabControl();
            _statisticsTabPage = new TabPage();
            _shoppingListsGridView = new DataGridView();
            _budgetsGridView = new DataGridView();
            _suggestionsTabPage = new TabPage();
            _tabControl.SuspendLayout();
            _statisticsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_shoppingListsGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_budgetsGridView).BeginInit();
            SuspendLayout();
            // 
            // _tabControl
            // 
            _tabControl.Controls.Add(_statisticsTabPage);
            _tabControl.Controls.Add(_suggestionsTabPage);
            _tabControl.Location = new Point(0, 2);
            _tabControl.Name = "_tabControl";
            _tabControl.SelectedIndex = 0;
            _tabControl.Size = new Size(798, 447);
            _tabControl.TabIndex = 0;
            // 
            // _statisticsTabPage
            // 
            _statisticsTabPage.Controls.Add(_shoppingListsGridView);
            _statisticsTabPage.Controls.Add(_budgetsGridView);
            _statisticsTabPage.Location = new Point(4, 29);
            _statisticsTabPage.Name = "_statisticsTabPage";
            _statisticsTabPage.Padding = new Padding(3);
            _statisticsTabPage.Size = new Size(790, 414);
            _statisticsTabPage.TabIndex = 0;
            _statisticsTabPage.Text = "Estatísticas";
            _statisticsTabPage.UseVisualStyleBackColor = true;
            // 
            // _shoppingListsGridView
            // 
            _shoppingListsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _shoppingListsGridView.Location = new Point(309, 3);
            _shoppingListsGridView.Name = "_shoppingListsGridView";
            _shoppingListsGridView.RowHeadersWidth = 51;
            _shoppingListsGridView.Size = new Size(300, 188);
            _shoppingListsGridView.TabIndex = 1;
            // 
            // _budgetsGridView
            // 
            _budgetsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _budgetsGridView.Location = new Point(3, 3);
            _budgetsGridView.Name = "_budgetsGridView";
            _budgetsGridView.RowHeadersWidth = 51;
            _budgetsGridView.Size = new Size(300, 188);
            _budgetsGridView.TabIndex = 0;
            // 
            // _sugestionsTabPage
            // 
            _suggestionsTabPage.Location = new Point(4, 29);
            _suggestionsTabPage.Name = "_sugestionsTabPage";
            _suggestionsTabPage.Padding = new Padding(3);
            _suggestionsTabPage.Size = new Size(790, 414);
            _suggestionsTabPage.TabIndex = 1;
            _suggestionsTabPage.Text = "Sugestões";
            _suggestionsTabPage.UseVisualStyleBackColor = true;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(_tabControl);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reports";
            _tabControl.ResumeLayout(false);
            _statisticsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_shoppingListsGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)_budgetsGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl _tabControl;
        private TabPage _statisticsTabPage;
        private TabPage _suggestionsTabPage;
        private DataGridView _shoppingListsGridView;
        private DataGridView _budgetsGridView;
    }
}