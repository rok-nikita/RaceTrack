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

namespace Ипподром.Views
{
    /// <summary>
    /// Логика взаимодействия для MenuPage.xaml
    /// </summary>
    public partial class MenuPage : Page
    {
        public MenuPage()
        {
            InitializeComponent();
        }

        private void ToHorse_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HorsePage());
        }

        private void ToJockey_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new JockeyPage());
        }

        private void ToOwner_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OwnerPage());
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void GoRace_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RacePage());
        }
    }
}
