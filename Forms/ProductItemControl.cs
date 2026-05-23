using iShopping.Data;
using iShopping.Data.Models;
using iShopping.Data.Models.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace iShopping.Forms
{
    public partial class ProductItemControl : UserControl
    {
        private IItem _item;
        private event EventHandler _itemChanged;
        private readonly AppDbContext _db;

        public ProductItemControl(EventHandler? handler, IItem item, AppDbContext db, bool shoppingMode = false)
        {
            _db = db;
            InitializeComponent();
            _itemChanged += (sender, e) => handler?.Invoke(sender, e);
            _item = item;

            // Apenas é possível marcar o item como adiquirido em modo de compra, caso contrário, apenas pode apagar o item.
            _productNameCheckBox.Enabled = shoppingMode;
            _deleteItemButton.Enabled = !shoppingMode;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsChecked
        {
            get => _productNameCheckBox.Checked;
            set => _productNameCheckBox.Checked = value;
        }

        public string Title
        {
            get => _productNameCheckBox.Text;
        }

        public string Price
        {
            get => _productQuantityAndUnitLabel.Text;
        }

        private void ProductNameCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _itemChanged?.Invoke(this, EventArgs.Empty);
        }

        private async void ProductItemControl_Load(object sender, EventArgs e)
        {
            _productNameCheckBox.Text = _item.Product.Name;
            _productQuantityAndUnitLabel.Text = $"{_item.Quantity} {_item.Product.MeasurementUnit}";
            _itemPriceLabel.Text = $"{_item.UnitPrice * _item.Quantity}";
        }
    }
}
