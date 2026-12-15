using System.Drawing;
using System.Windows.Forms;

namespace WonderShoes.AppForms
{
    partial class OrderListForm
    {
        private Button newOrderButton;
        private FlowLayoutPanel flowLayoutPanel1;

        private void InitializeComponent()
        {
            var panel1 = new Panel { Dock = DockStyle.Top, Height = 50 };
            newOrderButton = new Button
            {
                Location = new Point(20, 13),
                Width = 100,
                BackColor = Color.FromArgb(112, 178, 175),
                UseVisualStyleBackColor = false,
                Text = "Новый заказ"
            };
            panel1.Controls.Add(newOrderButton);

            flowLayoutPanel1 = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            splitContainer1.Panel2.Controls.Add(flowLayoutPanel1);
            splitContainer1.Panel2.Controls.Add(panel1);
            Name = "OrderListForm";
        }
    }
}
