using System;
using System.Collections.Generic;
using System.IO;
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
using Textbook.Classes;

namespace Textbook.Pages
{
    /// <summary>
    /// Логика взаимодействия для MenuPage.xaml
    /// </summary>
    public partial class MenuPage : Page
    {
        public MenuPage()
        {
            InitializeComponent();
            AppTitle.Text = AppInfo.AppName;
        }

        private void Student_ButtonClick(object sender, RoutedEventArgs e)
        {
            // Переходим на страницу для студента
            ClassNavigation.MainFrame.Navigate(new StudentPage());
        }

        private void Teacher_ButtonClick(object sender, RoutedEventArgs e)
        {
            // Переходим на страницу редактора
        }

        private void Reload_ButtonClick(object sender, RoutedEventArgs e)
        {
            var text = "Вы уверены, что хотите перезагрузить данные приложения?\nЭто действие удалит все текущие файлы!";
            if (MessageBox.Show(text, "Перезагрузка данных", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Удаляем папку приложения
                if (Directory.Exists(AppInfo.FolderPath))
                {
                    Directory.Delete(AppInfo.FolderPath, true);
                }

                AppStorage.Initialize();  // Инициализируем хранилище

                MessageBox.Show("Данные успешно перезагружены!", "Перезагрузка данных", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Exit_ButtonClick(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
