using BeautySaloon.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

namespace BeautySaloon.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddServicePage.xaml
    /// </summary>
    public partial class AddServicePage : Page
    {
        string ImagePath = null;
        public AddServicePage()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var db = SaloonEntities.GetContext();
            Service newService = new Service();

            if(!db.Service.Any(x => x.Title == tbTitle.Text))
                newService.Title = tbTitle.Text;
            else 
            {
                MessageBox.Show("Сервис с таким наименованием уже существует, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
                newService.Cost = decimal.Parse(tbCost.Text);
            if (int.TryParse(tbDuration.Text, out int value))
                newService.DurationInSeconds = value;
            else
            {
                MessageBox.Show("Некорректные данные в поле длительность, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            newService.Description = tbDescription.Text;
            newService.Discount = double.Parse(tbDiscount.Text) / 100;
            newService.MainImagePath = ImagePath;

            var context = new ValidationContext(newService);
            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            bool serviceValid = Validator.TryValidateObject(newService, context, results, true);


            if (!serviceValid)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var error in results)
                    sb.AppendLine(error.ToString());

                MessageBox.Show(sb.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                db.Service.Add(newService);
                db.SaveChanges();
                MessageBox.Show("Успешное добавление сервиса","Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new AdminPage());
            }
            catch (Exception)
            {
                MessageBox.Show("Неизвестная ошибка, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnNewImg_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            dialog.DefaultExt = ".png";

            bool? result = dialog.ShowDialog();

            if (result == true)
            {
                string filePath = dialog.FileName;

                filePath.Replace("\\", "\\\\");
                imgService.Source = new BitmapImage(new Uri(filePath));
                ImagePath = filePath;
            }
        }
    }
}
