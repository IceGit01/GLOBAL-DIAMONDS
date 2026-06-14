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
        private object loginCheck;

        public MainMenu()
        {
            InitializeComponent();
            
        }

        public MainMenu(object loginCheck)
        {
            this.loginCheck = loginCheck;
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

            Clients clients = new Clients();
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

            Discounts discounts = new Discounts();
            discounts.ShowDialog();
            this.Close();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            // Кнопка Отчеты
            Reports reports = new Reports();
            reports.ShowDialog();
            this.Close();
        }

        private void New_Order_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка новый заказ
            AddOrder addOrder = new AddOrder();
            addOrder.ShowDialog();
           
            

        }

        private void New_Product_Click(object sender, RoutedEventArgs e)
        {
            // Кпопка новый товар
            AddEditProduct addEditProduct = new AddEditProduct();
            addEditProduct.ShowDialog();
            

        }

        private void New_Client_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка новый клиент
            AddEditCustomer addEditCustomer = new AddEditCustomer();
            addEditCustomer.ShowDialog();
            
        }

        private void Create_Report_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка создать отчет
            AddReport addReport = new AddReport();
            addReport.ShowDialog();
           
        }

       

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            // Кнопка Выход из аккаунта на окно авторизация
            Authorization authorization = new Authorization();
            authorization.ShowDialog();
            this.Close();
        }
    }
}

