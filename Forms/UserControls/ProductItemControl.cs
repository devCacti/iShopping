using iShopping.Data;
using iShopping.Data.Models;
using iShopping.Data.Models.Base;
using System.ComponentModel;

namespace iShopping.Forms
{
    public partial class ProductItemControl : UserControl
    {
        private readonly IItem _item;
        private ShoppingListFormMode _mode;
        private readonly AppDbContext _db;

        public IItem Item => _item;
        public event EventHandler? ItemChanged;
        public event EventHandler? DeleteItem;

        public ProductItemControl(IItem item, AppDbContext db)
        {
            _db = db;
            InitializeComponent();

            _item = item;

            // Apenas é possível marcar o item como adiquirido em modo de compra, caso contrário, apenas pode apagar o item.
            _productNameCheckBox.Enabled = false;
            _productNameCheckBox.Visible = item is PlannedItem;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ShoppingListFormMode Mode
        {
            get => _mode;
            set
            {
                _mode = value;
                _productNameCheckBox.Enabled = _mode == ShoppingListFormMode.Shop;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsChecked
        {
            get => _productNameCheckBox.Checked;
            set => _productNameCheckBox.Checked = value;
        }

        public string Title => _itemNameLabel.Text;

        public string Price => _productQuantityAndUnitLabel.Text;

        private async void ProductItemControl_Load(object sender, EventArgs e) 
        {
            _item.Product = _db.Products.Find(_item.ProductId) ?? throw new Exception("Produto não encontrado");

            _productNameCheckBox.Visible = _item is PlannedItem;
            _productNameCheckBox.Checked = _item is PlannedItem plannedItem && plannedItem.Acquired;

            _itemNameLabel.Text = _item.Product.Name;
            _productQuantityAndUnitLabel.Text = $"{_item.Quantity} {_item.Product.MeasurementUnit}";
            _itemPriceLabel.Text = $"{_item.UnitPrice * _item.Quantity:F2} €";
        }

        private void DeleteItemButton_Click(object sender, EventArgs e) => DeleteItem?.Invoke(this, EventArgs.Empty);

        private void ProductNameCheckBox_CheckedChanged(object sender, EventArgs e) => ItemChanged?.Invoke(this, EventArgs.Empty);
    }
}
