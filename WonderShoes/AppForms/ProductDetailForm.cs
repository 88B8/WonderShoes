using System;
using System.ComponentModel.DataAnnotations;
using System.Windows.Forms;
using System.Linq;
using WonderShoes.AppModels;
using WonderShoes.Services;
using WonderShoes.Validators;

namespace WonderShoes.AppForms
{
    public partial class ProductDetailForm : ParentForm
    {
        private Product _product;

        public ProductDetailForm()
        {
            InitializeComponent();
            SetTitle("Карточка товара");
        }

        private void ProductDetailForm_Load(object sender, EventArgs e)
        {
            _product = Program.context.Product.Find(EntityId);
            ShowInfo();
            FillSizeComboBox();
            cartPanel.Visible = OrderManager.CanAddToCart();
            toCartButton.Enabled = sizeComboBox.Items.Count > 0;
        }

        private void ShowInfo()
        {
            manufacturerNameLabel.Text = $"Производитель: {_product.Manufacturer?.ManufacturerName}";
            productNameLabel.Text = $"Наименование: {_product.ProductName}";
            categoryLabel.Text = $"Категория: {_product.Category}";
            subcategoryLabel.Text = $"Подкатегория: {_product.Subcategory}";
            stockLabel.Text = $"Количество: {_product.GetStock()}";
            compositionLabel.Text = $"Состав: {_product.Сomposition}";
            descriptionLabel.Text = $"Описание: {_product.Description}";
            sizeRangeLabel.Text = $"Размерный ряд: {_product.GetSizeRange()}";
            priceLabel.Text = $"Цена: {_product.GetPrice():0.00} руб.";
            idLabel.Text = $"Id: {_product.IdProduct}";
            photoPictureBox.Image = _product.GetImage();
        }

        private void toCartButton_Click(object sender, EventArgs e)
        {
            var size = (ProductSize)sizeComboBox.SelectedItem;
            int amount = (int)amountNumericUpDown.Value;

            try
            {
                Order cart = OrderManager.GetOrCreateCart();
                StockValidator.NonNegative(cart, _product.IdProduct, size.Size.Value, amount);
                OrderManager.CreateOrUpdateOrderProduct(cart, _product, size.Size.Value, amount);
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Добавление в корзину", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Товар добавлен в корзину", "Товар добавлен в корзину",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormManager.NavigateTo(new ProductListForm(), this, false);
        }

        private void FillSizeComboBox()
        {
            sizeComboBox.DataSource = Program.context.ProductSize
                .Where(size => size.ProductId == EntityId && size.Stock > 0)
                .OrderBy(size => size.Size)
                .ToList();
        }
    }
}
