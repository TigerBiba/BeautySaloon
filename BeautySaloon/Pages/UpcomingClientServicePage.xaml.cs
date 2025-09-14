using BeautySaloon.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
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
    /// Логика взаимодействия для UpcomingClientServicePage.xaml
    /// </summary>
    public partial class UpcomingClientServicePage : Page
    {
        static List<ClientServiceStruct> info = new List<ClientServiceStruct>();
        private System.Windows.Threading.DispatcherTimer timer;
        public UpcomingClientServicePage()
        {
            InitializeComponent();

            ShowInfo();
            LViewUpcomingClientService.ItemsSource = info;

            timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(30);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            ShowInfo();
        }
        public static void ShowInfo()
        {
            var db = SaloonEntities.GetContext();

            var ClientService = db.ClientService.ToList().OrderBy(x => x.StartTime);

            foreach(var item in ClientService)
            {
                var client = db.Client.First(x => x.ID == item.ClientID);
                TimeSpan timeLeft = DateTime.Now - item.StartTime;
                string timeLeftString = GetTimeLeftString(item.StartTime);

                string background = "#ffffff";
                if (timeLeft.TotalMinutes <= 60)
                    background = "#ff8880";

                ClientServiceStruct clientServiceStruct = new ClientServiceStruct()
                {
                    STitle = db.Service.First(x => x.ID == item.ServiceID).Title,
                    ClientFullName = client.LastName + " " + client.FirstName + " " + client.Patronymic,
                    ClientEmail = client.Email,
                    ClientPhoneNumber = client.Phone,
                    StartTime = item.StartTime,
                    Left = timeLeftString,
                    Background = background
                };
                info.Add(clientServiceStruct);
            }
        }
        public struct ClientServiceStruct
        {
            public string STitle { get; set; }
            public string ClientFullName { get; set; }
            public string ClientEmail { get; set; }
            public string ClientPhoneNumber { get; set; }
            public DateTime StartTime {get; set; }
            public string Left {  get; set; }
            public string Background { get; set; }
        }
        private static string GetTimeLeftString(DateTime startTime)
        {
            TimeSpan timeLeft = startTime - DateTime.Now;

            if (timeLeft.TotalSeconds < 0)
                return "Запись завершена";

            if (timeLeft.TotalDays >= 1)
                return $"Осталось {(int)timeLeft.TotalDays} дней и {timeLeft.Hours} часов";

            if (timeLeft.TotalHours >= 1)
                return $"Осталось {(int)timeLeft.TotalHours} часов и {timeLeft.Minutes} минут";

            if (timeLeft.TotalMinutes >= 1)
                return $"Осталось {(int)timeLeft.TotalMinutes} минут";

            return "";
        }
    }
}
