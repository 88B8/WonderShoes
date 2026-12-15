using System;
using System.Linq;
using WonderShoes.AppModels;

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

        private void FillSizeComboBox()
        {
            sizeComboBox.DataSource = Program.context.ProductSize
                .Where(size => size.ProductId == EntityId && size.Stock > 0)
                .OrderBy(size => size.Size)
                .ToList();
        }
    }
}
