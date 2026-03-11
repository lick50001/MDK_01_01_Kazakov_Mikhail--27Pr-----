using Kino.Classes;
using Kino.Pages;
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

namespace Kino
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Kinoter kin = new Kinoter();
        public MainWindow()
        {
            InitializeComponent();
            OpenPages(kin);

            new KinoterContext(0, "Kupish", 15, 2250).Add();
        }

        public void OpenPages(Page page)
        {
            frame.Navigate(page);
        }
    }
}
