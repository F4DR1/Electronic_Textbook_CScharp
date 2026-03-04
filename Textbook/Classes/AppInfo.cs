using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Textbook
{
    internal class AppInfo
    {
        // Имя программы
        public static readonly string AppName = "Электронный учебник по C#";



        // Путь к папке программы для пользователя
        public static readonly string FolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppName);

        // Путь к папке временных файлов программы для пользователя
        public static readonly string TempFolderPath = Path.Combine(Path.GetTempPath(), AppName);


        // Название директории и архива данных учебника (учебные материалы)
        public static readonly string TextbookDataDirectoryPath = Path.Combine(FolderPath, "TextbookData");
        public static readonly string TextbookDataZipPath = $"{TextbookDataDirectoryPath}.zip";



        // Категории файлов
        public enum FileCategory
        {
            Теория,
            Практика,
            Тесты,
        }
    }
}
