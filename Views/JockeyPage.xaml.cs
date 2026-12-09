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
    /// Логика взаимодействия для JockeyPage.xaml
    /// </summary>
    public partial class JockeyPage : Page
    {
        public JockeyPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            JockeysGrid.ItemsSource = Horserace.db.Jockeys.ToList();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("вы подтверждаете дисквалификацию участника и его удаления из базы данных?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var CurrentJockeys = JockeysGrid.SelectedItem as Jockeys;
                Horserace.db.Jockeys.Remove(CurrentJockeys);
                Horserace.db.SaveChanges();

                JockeysGrid.ItemsSource = Horserace.db.Jockeys.ToList();
                MessageBox.Show("Успешно удалено");
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NewJockey());
        }
    }
}
