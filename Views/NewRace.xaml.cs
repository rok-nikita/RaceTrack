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
    /// Логика взаимодействия для NewRace.xaml
    /// </summary>
    public partial class NewRace : Page
    {
        public NewRace()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Races races = new Races();


            races.Date = Txb_Date.Text;
            races.Jockey_ID = int.Parse(Txb_Jockid.Text);
            races.Animal_ID = int.Parse(Txb_Aniid.Text);
            races.Bets = int.Parse(Txb_Bet.Text);

            Horserace.db.Races.Add(races);
            Horserace.db.SaveChanges();
            MessageBox.Show("Изменения сохранены");
            NavigationService.GoBack();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("вы отказываетесь от изменений?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                NavigationService.GoBack();
            }
        }
    }
}
