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
using Kino.Classes;
using Kino.Elements;

namespace Kino.Pages
{
    /// <summary>
    /// Логика взаимодействия для Kinoter.xaml
    /// </summary>
    public partial class Kinoter : Page
    {
        KinoterContext kinoteatr;
        public Item selectedItem = null;
        
        public Kinoter()
        {
            InitializeComponent();
            this.Loaded += (s, e) => LoadData();

            List<KinoterContext> AllKinoter = KinoterContext.Select();

            Parent.Children.Clear();

            foreach (KinoterContext item in AllKinoter)
            {
                Item uiItem = new Item(item);

                uiItem.MouseDown += Item_MouseDown;

                Parent.Children.Add(uiItem);
            }
        }

        private void LoadData()
        {
            List<KinoterContext> AllKinoter = KinoterContext.Select();
            Parent.Children.Clear();
            foreach (KinoterContext item in AllKinoter)
            {
                Item uiItem = new Item(item);
                uiItem.MouseDown += Item_MouseDown;
                Parent.Children.Add(uiItem);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPage());
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedItem != null)
            {
                NavigationService.Navigate(new EditPage(selectedItem.Context));
            }
            else
            {
                MessageBox.Show("Выберите элемент!");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedItem != null)
            {
                selectedItem.Context.Delete();
                Parent.Children.Remove(selectedItem);
            }
        }

        private void Item_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (selectedItem != null) selectedItem.SetSelected(false);

            selectedItem = sender as Item;

            if (selectedItem != null) selectedItem.SetSelected(true);
        }

        private void GoAfish(object sender, RoutedEventArgs e)
        {
            Afisha af = new Afisha();

            NavigationService.Navigate(af);
        }
    }
}
