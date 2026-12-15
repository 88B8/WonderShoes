using System.Drawing;
using System.Windows.Forms;

namespace WonderShoes.AppControls
{
    partial class OrderProductUserControl
    {
        private Label manufacturerNameLabel;
        private Label sizeLabel;
        private Label stockLabel;
        private Label priceLabel;
        private Label totalLabel;
        private Label idLabel;
        private PictureBox photoPictureBox;
        private Button deleteButton;

        private void InitializeComponent()
        {
            photoPictureBox = new PictureBox { Dock = DockStyle.Left, Width = 140, SizeMode = PictureBoxSizeMode.Zoom };
            manufacturerNameLabel = new Label { Location = new Point(155, 15), Size = new Size(420, 22) };
            sizeLabel = new Label { Location = new Point(155, 42), AutoSize = true };
            stockLabel = new Label { Location = new Point(155, 65), AutoSize = true };
            priceLabel = new Label { Location = new Point(590, 15), AutoSize = true };
            totalLabel = new Label { Location = new Point(590, 40), AutoSize = true };
            idLabel = new Label { Location = new Point(590, 65), AutoSize = true };
            deleteButton = new Button
            {
                Location = new Point(590, 91),
                Width = 130,
                BackColor = Color.FromArgb(112, 178, 175),
                UseVisualStyleBackColor = false,
                Text = "Удалить",
                Visible = false
            };
            deleteButton.Click += deleteButton_Click;
            Controls.AddRange(new Control[]
            {
                photoPictureBox, manufacturerNameLabel, sizeLabel, stockLabel, priceLabel, totalLabel, idLabel, deleteButton
            });
            Margin = new Padding(20, 0, 20, 20);
            BorderStyle = BorderStyle.FixedSingle;
            Size = new Size(740, 125);
            Name = "OrderProductUserControl";
        }
    }
}
