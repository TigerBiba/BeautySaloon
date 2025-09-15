using BeautySaloon.Entities;
using System;
using System.Collections;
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
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BeautySaloon.Pages
{
    /// <summary>
    /// Логика взаимодействия для ServiceEditPage.xaml
    /// </summary>
    public partial class ServiceEditPage : Page
    {
        private string newImagePath = null;
        Service selectedService;
        public ServiceEditPage(Service service)
        {
            InitializeComponent();

            selectedService = service;

            tbTitle.Text = service.Title;
            tbCost.Text = service.Cost.ToString();
            tbDuration.Text = service.DurationInSeconds.ToString();
            tbDescription.Text = service.Description;
            tbDiscount.Text = (service.Discount * 100).ToString();
            newImagePath = service.MainImagePath;

            if (service.MainImagePath != null && service.MainImagePath.StartsWith(" Услуги салона красоты"))
                imgService.Source = new BitmapImage(new Uri($"pack://application:,,,/{service.MainImagePath}"));
            else if (service.MainImagePath != null)
                imgService.Source = new BitmapImage(new Uri(service.MainImagePath));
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
                newImagePath = filePath;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var db = SaloonEntities.GetContext();

            selectedService.Title = tbTitle.Text;
            selectedService.Cost = decimal.Parse(tbCost.Text);
            if(int.TryParse(tbDuration.Text, out int value))
                selectedService.DurationInSeconds = value;
            else
            {
                MessageBox.Show("Некорректные данные в поле длительность, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            selectedService.Description = tbDescription.Text;
            selectedService.Discount = double.Parse(tbDiscount.Text) / 100;
            selectedService.MainImagePath = newImagePath;

            var context = new ValidationContext(selectedService);
            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            bool serviceValid = Validator.TryValidateObject(selectedService, context, results, true);

            if(!serviceValid)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var error in results)
                    sb.AppendLine(error.ToString());

                MessageBox.Show(sb.ToString(),"Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                db.SaveChanges();
                MessageBox.Show("Успешное изменение данных о сервисе","Успех",MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new AdminPage());
            }
            catch (Exception)
            {
                MessageBox.Show("Неизвестная ошибка, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
