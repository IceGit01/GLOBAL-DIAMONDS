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
using System.Windows.Shapes;

namespace GLOBAL_DIAMONDS.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для MainMenu.xaml
    /// </summary>
    public partial class MainMenu : Window
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка Каталог товаров

            ProductCatalog productcatalog = new ProductCatalog();
            productcatalog.ShowDialog();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            // Кнопка Клиенты

           Clients  clients = new Clients();
            clients.ShowDialog();
            this.Close();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            // Кнопка Заказы

            Orders orders = new Orders();
            orders.ShowDialog();
            this.Close();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            // Кнопка Скидки и акции

           
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            // Кнопка Отчеты

           
        }

        private void NewProduct_Click(object sender, RoutedEventArgs e)
        {

        }

        private void NewClient_Click(object sender, RoutedEventArgs e)
        {

        }

        private void NewOrder_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CreateReport_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
