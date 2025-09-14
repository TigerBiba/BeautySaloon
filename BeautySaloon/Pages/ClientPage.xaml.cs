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
using BeautySaloon.Entities;

namespace BeautySaloon.Pages
{
    /// <summary>
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        static List<ServiceStruct> serviceStructs = new List<ServiceStruct>();
        static int serviceAllCount = 0;
        public ClientPage()
        {
            InitializeComponent();

            SaloonEntities db = SaloonEntities.GetContext();
            var services = db.Service.ToList();
            ShowServices();

            LViewService.ItemsSource = serviceStructs;
            txtCounter.Text = $"{serviceStructs.Count} из {serviceAllCount}";
        }

        public void ShowServices()
        {
            SaloonEntities db = SaloonEntities.GetContext();
            var services = db.Service.ToList();

            serviceStructs = new List<ServiceStruct>();

            foreach (var item in services)
            {
                if (item.Discount == 0)
                {
                    ServiceStruct structA = new ServiceStruct
                    {
                        ID = item.ID,
                        STitle = item.Title,
                        Cost = null,
                        TrueCost = item.Cost,
                        Duration = item.DurationInSeconds * 60,
                        Discount = null,
                        ImgPuth = '/' + item.MainImagePath
                    };
                    serviceStructs.Add(structA);
                    continue;
                }

                ServiceStruct structS = new ServiceStruct
                {
                    ID = item.ID,
                    STitle = item.Title,
                    Cost = item.Cost,
                    TrueCost = item.Cost - item.Cost * (decimal)item.Discount,
                    Duration = item.DurationInSeconds / 60,
                    Discount = (int)(item.Discount * 100),
                    ImgPuth = '/' + item.MainImagePath,
                    Background = "#e1fce8"

                };
                serviceStructs.Add(structS);
            }
            serviceAllCount = serviceStructs.Count();
        }
        public struct ServiceStruct
        {
            public int ID { get; set; }
            public string STitle { get; set; }
            public decimal? Cost { get; set; }
            public decimal TrueCost { get; set; }
            public int Duration { get; set; }
            public int? Discount { get; set; }
            public string ImgPuth { get; set; }
            public string Background { get; set; }
        }

        public void SortItem()
        {
            ShowServices();

            if (cmbSortForPrice.SelectedIndex == 1)
                serviceStructs = serviceStructs.OrderBy(x => x.TrueCost).ToList();

            if (cmbSortForPrice.SelectedIndex == 2)
                serviceStructs = serviceStructs.OrderByDescending(x => x.TrueCost).ToList();

            if (cmbDiscountPrecent.SelectedIndex == 1)
                serviceStructs = serviceStructs.Where(x => x.Discount >= 0 && x.Discount <= 5).ToList();
            if (cmbDiscountPrecent.SelectedIndex == 2)
                serviceStructs = serviceStructs.Where(x => x.Discount >= 5 && x.Discount <= 15).ToList();
            if (cmbDiscountPrecent.SelectedIndex == 3)
                serviceStructs = serviceStructs.Where(x => x.Discount >= 15 && x.Discount <= 30).ToList();
            if (cmbDiscountPrecent.SelectedIndex == 4)
                serviceStructs = serviceStructs.Where(x => x.Discount >= 30 && x.Discount <= 70).ToList();
            if (cmbDiscountPrecent.SelectedIndex == 5)
                serviceStructs = serviceStructs.Where(x => x.Discount >= 70 && x.Discount < 100).ToList();

            serviceStructs = serviceStructs.Where(x => x.STitle.ToLower().Contains(tbFindForTitle.Text.ToLower())).ToList();
            LViewService.ItemsSource = null;
            LViewService.ItemsSource = serviceStructs;

            txtCounter.Text = $"{serviceStructs.Count} из {serviceAllCount}";
        }
        private void LViewService_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void cmbSortForPrice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SortItem();
        }

        private void cmbDiscountPrecent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SortItem();
        }

        private void tbFindForTitle_SelectionChanged(object sender, RoutedEventArgs e)
        {
            SortItem();
        }
    }
}
