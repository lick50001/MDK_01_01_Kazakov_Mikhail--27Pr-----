using Kino.Classes.Common; // Для AfishaContext
using Kino.Elements;       // Для ItemAfish
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Kino.Pages
{
    public partial class Afisha : Page
    {
        public ItemAfish selectedAfisha = null;

        public Afisha()
        {
            InitializeComponent();
            this.Loaded += (s, e) => LoadData();
        }

        private void LoadData()
        {
            List<AfishaContext> AllAfishes = AfishaContext.Select();

            Parent.Children.Clear();

            foreach (AfishaContext data in AllAfishes)
            {
                ItemAfish uiItem = new ItemAfish(data);

                uiItem.MouseDown += Item_MouseDown;

                Parent.Children.Add(uiItem);
            }
        }

        private void Item_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (selectedAfisha != null) selectedAfisha.SetSelected(false);

            selectedAfisha = sender as ItemAfish;

            if (selectedAfisha != null) selectedAfisha.SetSelected(true);
        }

        private void GoKinoter(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Kinoter());
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedAfisha != null)
            {
                selectedAfisha.Context.Delete();

                Parent.Children.Remove(selectedAfisha);
                selectedAfisha = null;
            }
            else
            {
                MessageBox.Show("Сначала выберите афишу!");
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditPadeAfish());
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedAfisha != null)
            {
                NavigationService.Navigate(new EditPadeAfish(selectedAfisha.Context));
            }
        }
    }
}