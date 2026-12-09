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
    /// Логика взаимодействия для OwnerPage.xaml
    /// </summary>
    public partial class OwnerPage : Page
    {
        public OwnerPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            OwnerGrid.ItemsSource = Horserace.db.Owners.ToList();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            
            if (MessageBox.Show("вы подтверждаете дисквалификацию лошади и его удаления владельца из базы данных?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var CurrentOwners = OwnerGrid.SelectedItem as Owners;
                Horserace.db.Owners.Remove(CurrentOwners);
                Horserace.db.SaveChanges();

                OwnerGrid.ItemsSource = Horserace.db.Owners.ToList();
                MessageBox.Show("Успешно удалено");
            }
        
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NewOwner());
        }
    }
}
