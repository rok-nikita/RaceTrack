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
    /// Логика взаимодействия для NewOwner.xaml
    /// </summary>
    public partial class NewOwner : Page
    {
        public NewOwner()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Owners owners = new Owners();


            owners.Name = Txb_name.Text;
            owners.Address = Txb_address.Text;
            owners.Animal_name = Txb_aniname.Text;

            Horserace.db.Owners.Add(owners);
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
