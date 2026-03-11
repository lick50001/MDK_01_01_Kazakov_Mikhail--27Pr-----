using Kino.Classes.Common;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Kino.Pages
{
    public partial class EditPadeAfish : Page
    {
        private AfishaContext _item;
        private bool _isEdit = false;

        public EditPadeAfish()
        {
            InitializeComponent();
            _item = new AfishaContext(0, 0, "", "", 0);
            _isEdit = false;
        }

        public EditPadeAfish(AfishaContext item)
        {
            InitializeComponent();
            _item = item;
            _isEdit = true;

            IdKinoter.Text = _item.id_kinoter.ToString();
            MovieName.Text = _item.name;
            MovieTime.Text = _item.time;
            Price.Text = _item.price.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _item.id_kinoter = int.Parse(IdKinoter.Text);
                _item.name = MovieName.Text;
                _item.time = MovieTime.Text;
                _item.price = int.Parse(Price.Text);

                if (_isEdit)
                    _item.Edit();
                else
                    _item.Add();

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка заполнения данных: " + ex.Message);
            }
        }
    }
}