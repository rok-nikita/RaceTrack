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
    /// Логика взаимодействия для NewHorse.xaml
    /// </summary>
    public partial class NewHorse : Page
    {
        public NewHorse()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Horses horses = new Horses();


            horses.Animal_name = Txb_Name.Text;
            horses.Breed = Txb_Breed.Text;
            horses.Gender = Txb_Gen.Text;
            horses.Age = int.Parse(Txb_Age.Text);

            Horserace.db.Horses.Add(horses);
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
