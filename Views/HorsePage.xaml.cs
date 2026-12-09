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
    /// Логика взаимодействия для HorsePage.xaml
    /// </summary>
    public partial class HorsePage : Page
    {
        public HorsePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            HorsesGrid.ItemsSource = Horserace.db.Horses.ToList();
        }

        private void HorsesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("вы подтверждаете дисквалификацию животного и его удаления из базы данных?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var CurrentHorses = HorsesGrid.SelectedItem as Horses;
                Horserace.db.Horses.Remove(CurrentHorses);
                Horserace.db.SaveChanges();

                HorsesGrid.ItemsSource = Horserace.db.Horses.ToList();
                MessageBox.Show("Успешно удалено");
            }


        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NewHorse());
        }
    }
}
