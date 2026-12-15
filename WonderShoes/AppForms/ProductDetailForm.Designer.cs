using System.Drawing;
using System.Windows.Forms;

namespace WonderShoes.AppForms
{
    partial class ProductDetailForm
    {
        private PictureBox photoPictureBox;
        private Label manufacturerNameLabel;
        private Label productNameLabel;
        private Label categoryLabel;
        private Label subcategoryLabel;
        private Label stockLabel;
        private Label compositionLabel;
        private Label descriptionLabel;
        private Label sizeRangeLabel;
        private Label priceLabel;
        private Label idLabel;
        private Panel cartPanel;
        private ComboBox sizeComboBox;
        private Label amountLabel;
        private NumericUpDown amountNumericUpDown;
        private Button toCartButton;

        private void InitializeComponent()
        {
            var infoPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(12)
            };
            photoPictureBox = new PictureBox
            {
                Dock = DockStyle.Left,
                Width = 240,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            manufacturerNameLabel = new Label { AutoSize = true };
            productNameLabel = new Label { AutoSize = true };
            categoryLabel = new Label { AutoSize = true };
            subcategoryLabel = new Label { AutoSize = true };
            stockLabel = new Label { AutoSize = true };
            compositionLabel = new Label { AutoSize = true, MaximumSize = new Size(500, 0) };
            descriptionLabel = new Label { AutoSize = true, MaximumSize = new Size(500, 0) };
            sizeRangeLabel = new Label { AutoSize = true };
            priceLabel = new Label { AutoSize = true };
            idLabel = new Label { AutoSize = true };
            infoPanel.Controls.AddRange(new Control[]
            {
                manufacturerNameLabel, productNameLabel, categoryLabel, subcategoryLabel,
                stockLabel, compositionLabel, descriptionLabel, sizeRangeLabel, priceLabel, idLabel
            });

            cartPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                BackColor = Color.FromArgb(210, 246, 231),
                Visible = false
            };
            var sizeLabel = new Label { Location = new Point(20, 17), AutoSize = true, Text = "Размер" };
            sizeComboBox = new ComboBox
            {
                Location = new Point(72, 13),
                Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            amountLabel = new Label { Location = new Point(322, 17), AutoSize = true, Text = "Количество" };
            amountNumericUpDown = new NumericUpDown
            {
                Location = new Point(397, 13),
                Width = 65,
                Minimum = 1,
                Maximum = int.MaxValue,
                Value = 1
            };
            toCartButton = new Button
            {
                Location = new Point(482, 12),
                Width = 95,
                BackColor = Color.FromArgb(112, 178, 175),
                UseVisualStyleBackColor = false,
                Text = "В корзину"
            };
            toCartButton.Click += toCartButton_Click;
            cartPanel.Controls.AddRange(new Control[]
            {
                sizeLabel, sizeComboBox, amountLabel, amountNumericUpDown, toCartButton
            });

            splitContainer1.Panel2.Controls.Add(infoPanel);
            splitContainer1.Panel2.Controls.Add(photoPictureBox);
            splitContainer1.Panel2.Controls.Add(cartPanel);
            Name = "ProductDetailForm";
            Load += ProductDetailForm_Load;
        }
    }
}
