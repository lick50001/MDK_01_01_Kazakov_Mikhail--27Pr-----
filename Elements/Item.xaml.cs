using Kino.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kino.Elements
{
    /// <summary>
    /// Логика взаимодействия для Item.xaml
    /// </summary>
    public partial class Item : UserControl
    {
        public KinoterContext Context { get; set; }
        public Item()
        {
            InitializeComponent();
        }
        public Item(KinoterContext kinoterCont)
        {
            InitializeComponent();
            this.Context = kinoterCont;

            tb_Name.Text = kinoterCont.name;
            tb_Count_Zal.Text = kinoterCont.count_zal.ToString();
            tb_Count_Places.Text = kinoterCont.count.ToString();
        }

        public void SetSelected(bool isSelected)
        {
            MainBorder.BorderBrush = isSelected ? Brushes.OrangeRed : Brushes.Transparent;
        }


    }
}
