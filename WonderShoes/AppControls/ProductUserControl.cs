using System;
using System.Globalization;
using System.Drawing;
using WonderShoes.AppConstants;
using System.Windows.Forms;
using WonderShoes.AppModels;
using WonderShoes.AppForms;
using WonderShoes.Services;

namespace WonderShoes.AppControls
{
    public partial class ProductUserControl : UserControl
    {
        private Product _product;

        public ProductUserControl(Product product)
        {
            InitializeComponent();
            _product = product;
            ShowInfo();
            HighlightRunningLow();
            ConnectProductClick(this);
        }

        private void ConnectProductClick(Control control)
        {
            control.Cursor = Cursors.Hand;
            control.Click += Product_Click;
            foreach (Control child in control.Controls)
            {
                ConnectProductClick(child);
            }
        }

        private void Product_Click(object sender, EventArgs e)
        {
            var currentForm = (ProductListForm)FindForm();
            var detailForm = new ProductDetailForm { EntityId = _product.IdProduct };
            FormManager.NavigateTo(detailForm, currentForm);
        }

        private void HighlightRunningLow()
        {
            if (_product.IsRunningLow())
            {
                this.BackColor = ColorTranslator.FromHtml(Constant.LightRed);
            }
        }

        private void ShowInfo()
        {
            manufacturerNameLabel.Text = $"{_product.Manufacturer.ManufacturerName} | {_product.ProductName}";
            categoryLabel.Text = $"Категория: {_product.Category}";
            stockLabel.Text = $"Количество: {_product.GetStock()}";
            compositionLabel.Text = $"Состав: {_product.Сomposition}";
            priceLabel.Text = $"Цена:\n {_product.GetPrice().ToString("0.00", CultureInfo.GetCultureInfo("ru-RU"))} руб.";
            idLabel.Text = $"Id: {_product.IdProduct}";
            photoPictureBox.Image = _product.GetImage();
        }
    }
}
