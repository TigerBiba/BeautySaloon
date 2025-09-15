using BeautySaloon.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
using static System.Net.Mime.MediaTypeNames;

namespace BeautySaloon.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddClientServicePage.xaml
    /// </summary>
    public partial class AddClientServicePage : Page
    {
        Service currentService;
        public AddClientServicePage(Service service)
        {
            InitializeComponent();

            currentService = service;
            txtServiceTitle.Text = $"Наименование услуги: {service.Title}";
            txtSrviceDuration.Text = $"Длительность: {service.DurationInSeconds / 60}мин.";
            var db = SaloonEntities.GetContext();

            cmbClients.ItemsSource = db.Client.ToList().Select(x => new ClientDisplay
            {
                FullName = $"{x.LastName} {x.FirstName} {x.Patronymic}".Trim(),
                Client = x
            }).ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var db = SaloonEntities.GetContext();

            ClientService clientService = new ClientService();

            clientService.ServiceID = currentService.ID;
            if (cmbClients.SelectedItem is ClientDisplay display)
                clientService.ClientID = display.Client.ID;
            else
            {
                MessageBox.Show("Вы не выбрали клиента, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (TimeSpan.TryParse(txtTime.Text, out TimeSpan time))
            {
                if(calDate.DisplayDate == null)
                {
                    MessageBox.Show("Вы не ввели дату, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DateTime date = calDate.DisplayDate;
                DateTime coolDate = date + time;
                clientService.StartTime = coolDate;
            }
            else
            {
                MessageBox.Show("Неверный формат данных, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                db.ClientService.Add(clientService);
                db.SaveChanges();
                MessageBox.Show("Успешное добавление данных", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new AdminPage());
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка, извинитесь", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
    public class ClientDisplay
    {
        public string FullName { get; set; }
        public Client Client { get; set; }

        public override string ToString()
        {
            return FullName;
        }
    }
}
