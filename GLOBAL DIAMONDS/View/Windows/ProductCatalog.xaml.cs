using GLOBAL_DIAMONDS.Model;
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
    /// Логика взаимодействия для ProductCatalog.xaml
    /// </summary>
    public partial class ProductCatalog : Window
    {
        private List<Products> products = App.context.Products.ToList();
        public ProductCatalog()
        {
            InitializeComponent();
            ProdiLV.ItemsSource = products;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка Выход в меню


            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            AddEditProduct addEditProduct = new AddEditProduct();
            addEditProduct.ShowDialog();
            this.Close();
        }
    }
}
