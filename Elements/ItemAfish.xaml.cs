using System.Windows.Controls;
using System.Windows.Media;
using Kino.Classes.Common;

namespace Kino.Elements
{
    public partial class ItemAfish : UserControl
    {
        public AfishaContext Context { get; set; }

        public ItemAfish()
        {
            InitializeComponent();
        }

        public ItemAfish(AfishaContext data)
        {
            InitializeComponent();
            this.Context = data;

            tb_Name.Text = data.name;
            tb_Time.Text = data.time;
            tb_Price.Text = data.price.ToString() + " руб.";
        }

        public void SetSelected(bool isSelected)
        {
            MainBorder.BorderBrush = isSelected ? Brushes.OrangeRed : Brushes.Transparent;
        }
    }
}