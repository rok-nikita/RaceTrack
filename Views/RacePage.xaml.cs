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
using Ипподром.Models;

namespace Ипподром.Views
{
    /// <summary>
    /// Логика взаимодействия для RacePage.xaml
    /// </summary>
    public partial class RacePage : Page
    {
        public RacePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RaceGrid.ItemsSource = Horserace.db.Races.ToList();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {

            if (MessageBox.Show("вы подтверждаете дисквалификацию животного и его удаления из базы данных?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var CurrentRaces = RaceGrid.SelectedItem as Races;
                Horserace.db.Races.Remove(CurrentRaces);
                Horserace.db.SaveChanges();

                RaceGrid.ItemsSource = Horserace.db.Races.ToList();
                MessageBox.Show("Успешно удалено");
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NewRace());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
