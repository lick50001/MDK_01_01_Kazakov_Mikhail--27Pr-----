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

namespace Kino.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        private KinoterContext _item; 
        private bool _isEdit = false;

        public EditPage()
        {
            InitializeComponent();
            _item = new KinoterContext(0, "", 0, 0);
            _isEdit = false;
        }

        public EditPage(KinoterContext item)
        {
            InitializeComponent();
            _item = item;
            _isEdit = true;

            Name.Text = _item.name;
            Count_Zal.Text = _item.count_zal.ToString();
            Count_Places.Text = _item.count.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _item.name = Name.Text;
            _item.count_zal = int.Parse(Count_Zal.Text);
            _item.count = int.Parse(Count_Places.Text);

            if (_isEdit)
                _item.Edit();
            else
                _item.Add();

            NavigationService.GoBack();
        }
    }
}
