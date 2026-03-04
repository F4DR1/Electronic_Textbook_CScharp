using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Textbook.Classes;

namespace Textbook
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        // Вызывается при старте программы
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AppStorage.DeleteTempFolder();  // Удаление папки временного хранилища (подстраховка)
            AppStorage.Initialize();  // Инициализация хранилища при первом запуске
        }

        // Вызывается при закрытии приложения пользователем
        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);

            AppStorage.DeleteTempFolder();  // Удаление папки временного хранилища
        }
    }
}
