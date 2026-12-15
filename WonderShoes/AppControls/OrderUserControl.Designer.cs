using System.Drawing;
using System.Windows.Forms;

namespace WonderShoes.AppControls
{
    partial class OrderUserControl
    {
        private Label dateLabel;
        private Label clientLabel;
        private Label statusLabel;
        private Label idLabel;

        private void InitializeComponent()
        {
            dateLabel = new Label { Location = new Point(20, 14), AutoSize = true, Text = "Дата" };
            clientLabel = new Label { Location = new Point(150, 14), AutoSize = true, Text = "Клиент" };
            statusLabel = new Label { Location = new Point(490, 14), AutoSize = true, Text = "Статус" };
            idLabel = new Label { Location = new Point(650, 14), AutoSize = true, Text = "Id" };
            Controls.AddRange(new Control[] { dateLabel, clientLabel, statusLabel, idLabel });
            BorderStyle = BorderStyle.FixedSingle;
            Margin = new Padding(20, 0, 20, 20);
            Size = new Size(740, 46);
            Name = "OrderUserControl";
        }
    }
}
