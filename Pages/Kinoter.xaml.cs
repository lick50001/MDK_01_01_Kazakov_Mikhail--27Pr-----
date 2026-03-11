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
using Kino.Elements;

namespace Kino.Pages
{
    /// <summary>
    /// Логика взаимодействия для Kinoter.xaml
    /// </summary>
    public partial class Kinoter : Page
    {
        public Item myItem = new Item();
        public Item selectedItem = null;
        public Kinoter()
        {
            InitializeComponent();
            myItem.MouseDown += Item_MouseDown;
            Parent.Children.Add(myItem);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Item_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (selectedItem != null) selectedItem.SetSelected(false);

            selectedItem = sender as Item;

            if (selectedItem != null) selectedItem.SetSelected(true);
        }
    }
}
