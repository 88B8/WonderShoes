using System.Drawing;
using System.Windows.Forms;

namespace WonderShoes.AppForms
{
    partial class OrderDetailForm
    {
        private Label clientLabel;
        private Label dateLabel;
        private Label statusLabel;
        private Label grandTotalLabel;
        private PictureBox editPictureBox;
        private PictureBox confirmPictureBox;
        private PictureBox deletePictureBox;
        private FlowLayoutPanel flowLayoutPanel1;

        private void InitializeComponent()
        {
            var orderPanel = new Panel { Dock = DockStyle.Top, Height = 85 };
            clientLabel = new Label { Location = new Point(20, 10), AutoSize = true };
            dateLabel = new Label { Location = new Point(20, 30), AutoSize = true };
            statusLabel = new Label { Location = new Point(20, 50), AutoSize = true };
            grandTotalLabel = new Label
            {
                Location = new Point(350, 30),
                AutoSize = true,
                Font = new Font(Font, FontStyle.Bold)
            };
            editPictureBox = new PictureBox
            {
                Location = new Point(630, 20),
                Size = new Size(32, 32),
                Image = SystemIcons.Information.ToBitmap(),
                SizeMode = PictureBoxSizeMode.Zoom,
                AccessibleName = "Редактировать заказ",
                Visible = false
            };
            confirmPictureBox = new PictureBox
            {
                Location = new Point(675, 20),
                Size = new Size(32, 32),
                Image = Properties.Resources.cart,
                SizeMode = PictureBoxSizeMode.Zoom,
                AccessibleName = "Подтвердить заказ",
                Cursor = Cursors.Hand,
                Visible = false
            };
            deletePictureBox = new PictureBox
            {
                Location = new Point(738, 20),
                Size = new Size(32, 32),
                Image = SystemIcons.Error.ToBitmap(),
                SizeMode = PictureBoxSizeMode.Zoom,
                AccessibleName = "Удалить заказ",
                Cursor = Cursors.Hand,
                Visible = false
            };
            confirmPictureBox.Click += confirmPictureBox_Click;
            deletePictureBox.Click += deletePictureBox_Click;
            orderPanel.Controls.AddRange(new Control[]
            {
                clientLabel, dateLabel, statusLabel, grandTotalLabel,
                editPictureBox, confirmPictureBox, deletePictureBox
            });

            flowLayoutPanel1 = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };
            splitContainer1.Panel2.Controls.Add(flowLayoutPanel1);
            splitContainer1.Panel2.Controls.Add(orderPanel);
            Name = "OrderDetailForm";
            Load += OrderDetailForm_Load;
        }
    }
}
