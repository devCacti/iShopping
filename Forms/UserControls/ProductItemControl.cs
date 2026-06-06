using iShopping.Data.Models;
using iShopping.Data.Models.Base;
using System.ComponentModel;

namespace iShopping.Forms
{
    public partial class ProductItemControl : UserControl
    {
        private Item _item;

        private ShoppingListForm.Mode _mode;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Item Item
        {
            get => _item;
            set => _item = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ShoppingListForm.Mode Mode
        {
            get => _mode;
            set
            {
                _mode = value;
                _checkBox.Enabled = _mode == ShoppingListForm.Mode.Shop;
            }
        }

        public event AcquiredChangedEventHandler? AcquiredChanged;

        public event RemoveButtonClickedEventHandler? RemoveButtonClicked;

        public ProductItemControl(Item item, ShoppingListForm.Mode mode, bool readOnly)
        {
            InitializeComponent();

            Item = item;
            Mode = mode;

            if (readOnly)
            {
                _checkBox.Enabled = false;
                _removeButton.Enabled = false;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (Item is PlannedItem plannedItem)
            {
                _checkBox.Checked = plannedItem.Acquired;
            }
            else
            {
                _checkBox.Visible = false;
            }

            _nameLabel.Text = Item.Product.Name;
            _quantityLabel.Text = $"{Item.Quantity} {Item.Product.MeasurementUnit}";
            _priceLabel.Text = $"{Item.UnitPrice * Item.Quantity:F2} €";
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            AcquiredChanged?.Invoke(this, Item, _checkBox.Checked);
        }

        private void RemoveButton_Click(object sender, EventArgs e)
        {
            RemoveButtonClicked?.Invoke(this, Item);
        }

        public delegate void AcquiredChangedEventHandler(ProductItemControl sender, Item item, bool acquired);

        public delegate void RemoveButtonClickedEventHandler(ProductItemControl sender, Item item);
    }
}