using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using Textbook.Classes;

namespace Textbook.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentPage.xaml
    /// </summary>
    public partial class StudentPage : Page
    {
        private List<Button> sectionsButtons { get; set; }  // Кнопки разделов
        private int selectedSectionsButtonIndex = -1;  // Активный раздел

        private Style buttonStyle { get; set; }  // Стиль для второстепенных кнопок


        /// <summary>
        /// Конструктор страницы
        /// </summary>
        public StudentPage()
        {
            InitializeComponent();
            AppTitle.Text = AppInfo.AppName;

            // Устаналвиваем стиль для кнопок
            buttonStyle = (Style)FindResource("SecondaryButton");

            // Устанавливаем выбранную категорию файлов
            SetSelectedCategoryButton(AppInfo.FileCategory.Теория);  // Изменяем активности кнопок

            // Подписываемся на событие Loaded (загрузка станицы)
            this.Loaded += Page_Loaded;
        }


        // Обновляем список кнопок каждый раз при переходе на страницу
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateListSectionsButtons();
        }



        /// <summary>
        /// Обновляем список кнопок разделов
        /// </summary>
        private void UpdateListSectionsButtons()
        {
            // Создаём список кнопок разделов
            sectionsButtons = new List<Button>();  // Обнуляем список кнопок разделов
            var sectionsDirectoriesPaths = AppStorage.GetZipSubDirectoriesPaths(AppInfo.TextbookDataZipPath);  // Получаем список путей разделов
            if (sectionsDirectoriesPaths != null)
            {
                foreach (var sectionPath in sectionsDirectoriesPaths)
                {
                    // Создаем кнопку с именем папки
                    Button newButton = new Button
                    {
                        Tag = sectionPath,
                        Content = Path.GetFileName(sectionPath),  // Имя кнопки - имя директории
                        Style = buttonStyle,
                        Width = 350,
                        Height = 40,
                        Margin = new Thickness(0, 5, 0, 5),
                    };
                    newButton.Click += Section_ButtonClick;  // Событие нажатия кнопки
                    sectionsButtons.Add(newButton);  // Добавляем кнопки в список кнопок разделов
                }

                // Обновляем кнопки разделов на панели (визуально)
                UpdateSectionsButtons();
            }
        }

        /// <summary>
        /// Обновляем кнопки разделов (визуально)
        /// </summary>
        private void UpdateSectionsButtons()
        {
            // Если не выбран ни один раздел, но разделы есть - выбираем первый раздел
            if (selectedSectionsButtonIndex == -1 && sectionsButtons.Count > 0)
            {
                selectedSectionsButtonIndex = 0;
            }

            // Добавляем кнопки из списка на панель
            SectionsPanel.Children.Clear();  // Обнуляем содержимое панели разделов
            for (int i = 0; i < sectionsButtons.Count; i++)
            {
                var newButton = sectionsButtons[i];
                if (i == selectedSectionsButtonIndex)
                {
                    newButton.IsEnabled = false;  // Делаем кнопку выбранной
                }
                else
                {
                    newButton.IsEnabled = true;  // Делаем кнопку не выбранной
                }
                SectionsPanel.Children.Add(newButton);
            }

            // Обновляем содержимое разделов на панели (визуально)
            UpdateContentPanel();
        }

        /// <summary>
        /// Обновляем содержимое разделов (визуально)
        /// </summary>
        private void UpdateContentPanel()
        {
            // Выбираем категорию
            string category = SelectCategory();

            // Исключение
            if (category == null)
            {
                // Возможно сделать что-то, если вдруг не выбрана ни одна кнопка
                return;
            }
            // Исключение
            if (selectedSectionsButtonIndex == -1)
            {
                // Отсутствует выбранная кнопка раздела!!
                return;
            }

            ContentPanel.Children.Clear();  // Очищаем содержимое панели контента (визуально)


            // Путь до папки категории
            string sectionPath = sectionsButtons[selectedSectionsButtonIndex].Tag as string;  // Путь до директории раздела
            string categoryPath = Path.Combine(sectionPath, category);  // Путь до директории категории


            // Получаем все пути поддиректорий (тем) выбранной категории в разделе
            List<string> directoriesPaths = AppStorage.GetZipSubDirectoriesPaths(AppInfo.TextbookDataZipPath, categoryPath);
            foreach (var dPath in directoriesPaths)
            {
                // Создаем StackPanel для содержимого
                StackPanel expanderContent = new StackPanel()
                {
                    Orientation = Orientation.Vertical,
                    Width = Double.NaN,
                    Height = Double.NaN,
                };

                // Получаем все пути файлов (подтем) в папке темы
                List<string> filesPaths = AppStorage.GetZipFilesPaths(AppInfo.TextbookDataZipPath, dPath);
                if (filesPaths.Count == 0)
                {
                    // Если вдруг нет файлов
                    if (expanderContent.Children.Count == 0)
                    {
                        TextBlock text = new TextBlock
                        {
                            Text = "Нет файлов.",
                        };
                        expanderContent.Children.Add(text);
                    }
                }
                else
                {
                    // Добавляем кнопки открытия файлов
                    foreach (var fPath in filesPaths)
                    {
                        // Создаем кнопку с именем файла
                        Button newButton = new Button
                        {
                            Content = new TextBlock()
                            {
                                Text = Path.GetFileNameWithoutExtension(fPath),  // Имя кнопки - Имя файла
                                FontSize = 16,
                                TextTrimming = TextTrimming.CharacterEllipsis, // Обрезает текст с "..."
                                TextAlignment = TextAlignment.Center,
                            },
                            Tag = fPath,
                            Width = 350,
                            Height = 40,
                        };
                        newButton.Click += File_ButtonClick;  // Нажатие на кнопку файла
                        expanderContent.Children.Add(newButton);  // Добавляем кнопку в панель Expander
                    }
                }

                // Создаём хранилище содержимого директории
                Expander categoryExpander = new Expander
                {
                    Header = Path.GetFileName(dPath),  // Название Expander - Имя директории
                    IsExpanded = false,  // Раскрыто ли по умолчанию
                    Width = 250,
                    Background = Brushes.LightGray,  // Цвет фона
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#67217a")),  // Цвет обводки
                    BorderThickness = new Thickness(1),  // Толщина обводки
                    Padding = new Thickness(5),  // Отступ внутри границы
                    Margin = new Thickness(0,5,0,5),

                    // Содержимое хранилища
                    Content = new Viewbox
                    {
                        Stretch = Stretch.UniformToFill,
                        Width = 240,
                        Child = expanderContent,  // Сама панель с кнопками/текстом
                    },
                };

                // Добавляем Expander в нужную область окна
                ContentPanel.Children.Add(categoryExpander);
            }
        }





        // Нажатие на любую кнопку раздела
        private void Section_ButtonClick(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            // Получаем индекс
            selectedSectionsButtonIndex = -1;
            for (int i = 0; i < sectionsButtons.Count; i++)
            {
                // Если пути до директории совпадают
                if (sectionsButtons[i].Tag as string == button.Tag as string)
                {
                    // Устанавливаем активный раздел
                    selectedSectionsButtonIndex = i;
                    break;
                }
            }

            // Обновляем кнопки
            UpdateSectionsButtons();
        }

        // Нажатие на любую кнопку файла
        private void File_ButtonClick(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            string filePath = button.Tag as string;

            var tempFilePath = AppStorage.UnzipFile(filePath, AppInfo.TextbookDataZipPath, AppInfo.TempFolderPath);

            // Если вернулся путь до файла и такой файл существует
            if (tempFilePath != null && File.Exists(tempFilePath))
            {
                // Открываем файл
                try
                {
                    // Запуск файла в программе по умолчанию
                    OpenFile(tempFilePath);
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка открытия файла: {ex.Message}");
                }
            }

            // Ошибка открытия файла
            MessageBox.Show("Не удалось открыть файл...\nПопробуйте снова.", "Ошибка открытия файла", MessageBoxButton.OK, MessageBoxImage.Error);
        }





        /// <summary>
        /// Возвращает активную категорию на основе активностей кнопок категорий
        /// </summary>
        /// <returns>Активная категория</returns>
        private string SelectCategory()
        {
            if (!TheoryButton.IsEnabled)
            {
                return AppInfo.FileCategory.Теория.ToString();
            }
            else if (!PracticButton.IsEnabled)
            {
                return AppInfo.FileCategory.Практика.ToString();
            }
            else if (!TestsButton.IsEnabled)
            {
                return AppInfo.FileCategory.Тесты.ToString();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Устанавливает активности для кнопок
        /// </summary>
        /// <param name="selectedCategory">Выбранная категория</param>
        private void SetSelectedCategoryButton(AppInfo.FileCategory selectedCategory)
        {
            // Теория
            if (selectedCategory == AppInfo.FileCategory.Теория)
            {
                TheoryButton.IsEnabled = false;
            }
            else
            {
                TheoryButton.IsEnabled = true;
            }

            // Практика
            if (selectedCategory == AppInfo.FileCategory.Практика)
            {
                PracticButton.IsEnabled = false;
            }
            else
            {
                PracticButton.IsEnabled = true;
            }

            // Тесты
            if (selectedCategory == AppInfo.FileCategory.Тесты)
            {
                TestsButton.IsEnabled = false;
            }
            else
            {
                TestsButton.IsEnabled = true;
            }
        }


        // Нажатие на кнопку "Теория"
        private void Theory_ButtonClick(object sender, RoutedEventArgs e)
        {
            SetSelectedCategoryButton(AppInfo.FileCategory.Теория);  // Изменяем активности кнопок

            // Обновление содержимого разделов
            UpdateContentPanel();
        }

        // Нажатие на кнопку "Практические работы"
        private void Practic_ButtonClick(object sender, RoutedEventArgs e)
        {
            SetSelectedCategoryButton(AppInfo.FileCategory.Практика);  // Изменяем активности кнопок

            // Обновление содержимого разделов
            UpdateContentPanel();
        }

        // Нажатие на кнопку "Тесты"
        private void Tests_ButtonClick(object sender, RoutedEventArgs e)
        {
            SetSelectedCategoryButton(AppInfo.FileCategory.Тесты);  // Изменяем активности кнопок

            // Обновление содержимого разделов
            UpdateContentPanel();
        }


        // Нажатие на кнопку "В меню"
        private void Menu_ButtonClick(object sender, RoutedEventArgs e)
        {
            // Возвращаемся в меню
            while (ClassNavigation.MainFrame.CanGoBack)
            {
                ClassNavigation.MainFrame.GoBack();
            }
        }


        // Нажатие на кнопку "Скачать рабочую тетрадь"
        private void DownloadWorkbook_ButtonClick(object sender, RoutedEventArgs e)
        {
            // Создаём экземпляр диалога для сохранения файла
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Все файлы (*.*)|*.*",  // Фильтрация по типу файла
                FileName = "Рабочая тетрадь.docx",  // Имя файла по умолчанию
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),  // Начальная директория
            };

            // Показываем диалог и проверяем, был ли выбран путь сохранения
            bool? result = saveFileDialog.ShowDialog();
            if (result == true)
            {
                // Получаем выбранный путь к файлу
                string filePath = saveFileDialog.FileName;
                try
                {
                    // Сохраняем данные в файл
                    var workbookZipPath = Path.Combine(AppInfo.FolderPath, "Workbook.zip");
                    AppStorage.UnzipFile("Workbook.docx", workbookZipPath, Path.GetDirectoryName(filePath), Path.GetFileName(filePath));

                    var text = $"Вы загрузили тетрадь по адресу: \"{filePath}\".\nХотите её открыть?";
                    var openResult = MessageBox.Show(text, "Загрузка тетради", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (openResult == MessageBoxResult.Yes)
                    {
                        // Запуск файла в программе по умолчанию
                        OpenFile(filePath);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");

                    var text = "Не удалось загрузить тетрадь.\nПопробуйте ещё раз.";
                    MessageBox.Show(text, "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }





        /// <summary>
        /// Запуск файла в программе по умолчанию
        /// </summary>
        /// <param name="path">Путь до файла</param>
        private void OpenFile(string path)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true,  // Используем оболочку для открытия программы по умолчанию
            });
        }
    }
}
