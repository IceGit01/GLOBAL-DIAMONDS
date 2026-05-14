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
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Window
    {
        public Authorization()
        {
            InitializeComponent();


            this.MouseLeftButtonDown += (s, e) => this.DragMove();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Элемент крестик
 
            this.Close();
        }

       

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            // Забыли пароль, функционал


        }

       

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка войти
            if (string.IsNullOrWhiteSpace(LoginTb.Text))
            {
                MessageBox.Show("Введите код администратора!", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                LoginTb.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(PassTb.Password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка",
                             MessageBoxButton.OK, MessageBoxImage.Warning);
                LoginTb.Focus();
                return;
            }

            MainMenu mainMenu = new MainMenu();
            mainMenu.ShowDialog();
            this.Close();
        }

        private void RegBtn_Click(object sender, RoutedEventArgs e)
        {
            // Кнопка регистрации
            Registration createAccount = new Registration();
            createAccount.ShowDialog();
            this.Close();
        }
    }
}
