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
    /// Логика взаимодействия для NewJockey.xaml
    /// </summary>
    public partial class NewJockey : Page
    {
        public NewJockey()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Jockeys jockeys = new Jockeys();


            jockeys.Jockeys_name = Txb_name.Text;
            jockeys.Address = Txb_address.Text;
            jockeys.Animal_ID = int.Parse(Txb_aniid.Text);

            Horserace.db.Jockeys.Add(jockeys);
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
