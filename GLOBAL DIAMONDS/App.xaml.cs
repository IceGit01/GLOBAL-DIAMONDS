using GLOBAL_DIAMONDS.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace GLOBAL_DIAMONDS
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Yakovenko_Ювелирка_BDEntities context = new Yakovenko_Ювелирка_BDEntities();
        public static User user = new User();
    }
}
