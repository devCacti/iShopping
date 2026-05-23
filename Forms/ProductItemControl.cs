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
        private readonly AppDbContext _db;

        public IItem Item => _item;
        public event EventHandler? ItemChanged;
        public event EventHandler? DeleteItem;

        public ProductItemControl(IItem item, AppDbContext db, bool shoppingMode = false)
        {
            _db = db;
            InitializeComponent();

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

        private async void ProductItemControl_Load(object sender, EventArgs e)
        {
            _productNameCheckBox.Text = _item.Product.Name;
            _productQuantityAndUnitLabel.Text = $"{_item.Quantity} {_item.Product.MeasurementUnit}";
            _itemPriceLabel.Text = $"{_item.UnitPrice * _item.Quantity}";
        }

        private void DeleteItemButton_Click(object sender, EventArgs e)
        {
            DeleteItem?.Invoke(this, EventArgs.Empty);
        }

        private void ProductNameCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            ItemChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
