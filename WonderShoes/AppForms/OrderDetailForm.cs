using System;
using WonderShoes.AppConstants;
using WonderShoes.AppControls;
using WonderShoes.AppModels;
using WonderShoes.Services;

namespace WonderShoes.AppForms
{
    public partial class OrderDetailForm : ParentForm
    {
        private Order _order;

        public OrderDetailForm()
        {
            InitializeComponent();
        }

        private void OrderDetailForm_Load(object sender, EventArgs e)
        {
            _order = Program.context.Order.Find(EntityId);
            SetTitle($"Заказ {EntityId}");
            ShowInfo();
            ShowConfirmIcon();
            ShowDeleteIcon();
            editPictureBox.Visible = OrderManager.CanEdit(_order);
            ShowOrderProduct();
        }

        private void ShowInfo()
        {
            clientLabel.Text = $"Клиент: {_order.User}";
            dateLabel.Text = $"Дата: {_order.Date:d}";
            statusLabel.Text = $"Статус: {_order.Status}";
            grandTotalLabel.Text = $"Итого по заказу: {_order.GrandTotal():0.00} руб.";
        }

        private void ShowConfirmIcon()
        {
            confirmPictureBox.Visible = OrderManager.CanEditAndConfirmCart(_order);
        }

        private void ShowDeleteIcon()
        {
            deletePictureBox.Visible = OrderManager.CanDelete(_order);
        }

        private void ShowOrderProduct()
        {
            foreach (OrderProduct position in _order.OrderProduct)
            {
                flowLayoutPanel1.Controls.Add(new OrderProductUserControl(position));
            }
        }

        private void confirmPictureBox_Click(object sender, EventArgs e)
        {
            if (OrderManager.UpdateOrder(_order, DateTime.Now, Constant.Confirmed))
            {
                FormManager.NavigateTo(new ProductListForm(), this, false);
            }
        }

        private void deletePictureBox_Click(object sender, EventArgs e)
        {
            if (OrderManager.DeleteOrder(_order))
            {
                FormManager.NavigateTo(new ProductListForm(), this, false);
            }
        }
    }
}
