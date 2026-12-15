using System;
using System.Windows.Forms;
using WonderShoes.AppForms;
using WonderShoes.AppModels;
using WonderShoes.Services;

namespace WonderShoes.AppControls
{
    public partial class OrderProductUserControl : UserControl
    {
        private readonly OrderProduct _orderProduct;

        public OrderProductUserControl()
        {
            InitializeComponent();
        }

        public OrderProductUserControl(OrderProduct orderProduct) : this()
        {
            _orderProduct = orderProduct;
            ShowInfo();
            deleteButton.Visible = OrderManager.CanEditAndConfirmCart(_orderProduct.Order);
        }

        private void ShowInfo()
        {
            Product product = _orderProduct.Product;
            manufacturerNameLabel.Text = $"{product.Manufacturer?.ManufacturerName} | {product.ProductName}";
            sizeLabel.Text = $"Размер: {_orderProduct.Size}";
            stockLabel.Text = $"Количество: {_orderProduct.Amount}";
            priceLabel.Text = $"Цена: {_orderProduct.OrderProductPrice:0.00} руб.";
            totalLabel.Text = $"Сумма: {_orderProduct.Amount * _orderProduct.OrderProductPrice:0.00} руб.";
            idLabel.Text = $"Id: {product.IdProduct}";
            photoPictureBox.Image = product.GetImage();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (OrderManager.DeleteOrderProduct(_orderProduct))
            {
                var currentForm = (OrderDetailForm)FindForm();
                var detailForm = new OrderDetailForm { EntityId = currentForm.EntityId };
                FormManager.NavigateTo(detailForm, currentForm, false);
            }
        }
    }
}
