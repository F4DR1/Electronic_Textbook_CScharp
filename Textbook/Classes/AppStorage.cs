using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Textbook.Classes
{
    internal class AppStorage
    {
        // Список файлов для копирования и их путей сохранения
        private static readonly string[][] resourceFiles =
        {
            // Путь до файла в ресурсах  |  Путь копирования файла  |  Название скопированного файла
            // Рабочая тетрадь
            new string[] {
                "Resources\\Data\\Workbook.docx",
                AppInfo.FolderPath,
                "Workbook.docx"
            },

            // Учебные файлы
            #region Теория
            #region Раздел 1.
            #region Тема 1.1.
            new string[] {
                "Resources\\Data\\Теория 1.1.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 1.1. Языки программирования"),
                "1.1.1. Развитие языков программирования. Обзор языков программирования.pdf"
            },
            new string[] {
                "Resources\\Data\\История появления и развития программирования и ЭВМ.mp4",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 1.1. Языки программирования"),
                "История появления и развития программирования и ЭВМ.mp4"
            },
            new string[] {
                "Resources\\Data\\Популярные языки программирования.mp4",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 1.1. Языки программирования"),
                "Популярные языки программирования.mp4"
            },
            new string[] {
                "Resources\\Data\\Теория 1.1.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 1.1. Языки программирования"),
                "1.1.2. Области применения языков программирования. Стандарты языков программирования.pdf"
            },
            new string[] {
                "Resources\\Data\\Компилятор и интерпретатор.mp4",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 1.1. Языки программирования"),
                "Компилятор и интерпретатор.mp4"
            },
            #endregion
            
            #region Тема 1.2.
            new string[] {
                "Resources\\Data\\Теория 1.2.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 1.2. Типы данных"),
                "1.2.1. Типы данных.pdf"
            },
            new string[] {
                "Resources\\Data\\Переменные и типы данных.mp4",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 1.2. Типы данных"),
                "Переменные и типы данных.mp4"
            },
            #endregion
            #endregion

            #region Раздел 2.
            #region Тема 2.1.
            new string[] {
                "Resources\\Data\\Теория 2.1.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.1. Основные понятия алгоритмизации.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.2. Общие принципы построения алгоритмов.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.3.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.3. Основные алгоритмические конструкции.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.4.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.4. Логические основы алгоритмизации. Основы алгебры логики.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.5.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.5. Структура программы. Ввод и вывод данных. Оператор присваивания.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.6.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.6. Условный оператор. Оператор выбора.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.7.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.7. Циклы.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.8.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.8. Массивы. Двумерные массивы. Строки.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.9.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.9. Структурированный тип данных – множество.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.1.10.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2.1.10. Комбинированный тип данных – запись.pdf"
            },
            #endregion

            #region Тема 2.2.
            new string[] {
                "Resources\\Data\\Теория 2.2.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.2. Программирование на одном из процедурных языков (C#)"),
                "2.2.1. C#. Основные элементы языка.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.2.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.2. Программирование на одном из процедурных языков (C#)"),
                "2.2.2. Операторы языка. Синтаксис операторов.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.2.3.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.2. Программирование на одном из процедурных языков (C#)"),
                "2.2.3. C# . Массивы как структурированный тип данных.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.2.4.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.2. Программирование на одном из процедурных языков (C#)"),
                "2.2.4. Обработка массивов.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.2.5.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.2. Программирование на одном из процедурных языков (C#)"),
                "2.2.5. C# Структурированные типы данных - строки и множества.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.2.6.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.2. Программирование на одном из процедурных языков (C#)"),
                "2.2.6. Операции со строками.pdf"
            },
            #endregion

            #region Тема 2.3.
            new string[] {
                "Resources\\Data\\Теория 2.3.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.1. Понятие подпрограммы.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.2. Организация процедур, стандартные процедуры.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.3.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.3. Формальные и фактические параметры.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.4.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.4. Функции - способы организации и описание.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.5.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.5. Программирование рекурсивных алгоритмов.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.6.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.6. Типы файлов. Организация доступа к файлам.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.7.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.7. Файлы произвольного доступа.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.8.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.8. Открытие и закрытие файла произвольного доступа.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.9.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.9. Использование файла произвольного доступа.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 2.3.10.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2.3.10. Стандартные процедуры и функции для файлов разного типа.pdf"
            },
            #endregion
            #endregion

            #region Раздел 3.
            #region Тема 3.1.
            new string[] {
                "Resources\\Data\\Теория 3.1.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.1. Основные принципы объектно-ориентированного программирования"),
                "3.1.1. История развития ООП. Базовые понятия.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 3.1.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.1. Основные принципы объектно-ориентированного программирования"),
                "3.1.2. Событийно-управляемая модель программирования.pdf"
            },
            #endregion

            #region Тема 3.2.
            new string[] {
                "Resources\\Data\\Теория 3.2.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.2. Знакомство с одной из интегрированных сред разработчика"),
                "3.2.1. Требования к аппаратным и программным средствам интегрированной среды разработчика.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 3.2.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.2. Знакомство с одной из интегрированных сред разработчика"),
                "3.2.2. Форма и размещение на ней управляющих элементов.pdf"
            },
            #endregion

            #region Тема 3.3.
            new string[] {
                "Resources\\Data\\Теория 3.3.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "3.3.1. Проектирование объектно-ориентированного приложения.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 3.3.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "3.3.2. Создание интерфейса пользователя. Программирование приложения.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 3.3.3.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "3.3.3. Тестирование, отладка приложения. Создание документации.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 3.3.4.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "3.3.4. Классы объектно-ориентированного языка программирования.pdf"
            },
            new string[] {
                "Resources\\Data\\Теория 3.3.5.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "3.3.5. Объявление класса, свойств и методов экземпляра класса.pdf"
            },
            #endregion

            #region Тема 3.4.
            new string[] {
                "Resources\\Data\\Теория 3.4.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Теория}\\" +
                    "Тема 3.4. Визуальное событийно-управляемое программирование"),
                "3.4.1. Основные компоненты (элементы управления) интегрированной среды разработки.pdf"
            },
            #endregion
            #endregion
            #endregion


            #region Практика
            #region Раздел 1.
            #region Тема 1.1.
            new string[] {
                "Resources\\Data\\Практика 1.1.1.mp4",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 1.1. Языки программирования"),
                "1. Установка IDE и настройка рабочего места.mp4"
            },
            new string[] {
                "Resources\\Data\\Практика 1.1.2.mkv",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 1.1. Языки программирования"),
                "2. Проект C# и основные разделы консольного приложения.mkv"
            },
            new string[] {
                "Resources\\Data\\Практика 1.1.3.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 1.1. Языки программирования"),
                "Задание.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 1.1.4.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 1.1. Языки программирования"),
                "Лабораторные работы.pdf"
            },
            #endregion

            #region Тема 1.2.
            new string[] {
                "Resources\\Data\\Практика 1.2.1.pptx",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 1.2. Типы данных"),
                "1. Алгоритмы. Блок-схемы.pptx"
            },
            new string[] {
                "Resources\\Data\\Практика 1.2.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 1.2. Типы данных"),
                "Составление блок-схем алгоритмов.pdf"
            },
            #endregion
            #endregion

            #region Раздел 2.
            #region Тема 2.1.
            new string[] {
                "Resources\\Data\\Практика 2.1.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "1. Составление программ линейной структуры.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 2.1.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "2. Составление программ разветвляющейся структуры.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 2.1.3.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "3. Составление программ циклической структуры.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 2.1.4.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.1. Основные принципы алгоритмизации и программирования"),
                "4. Обработка одномерных и двумерных массивов.pdf"
            },
            #endregion

            #region Тема 2.2.
            new string[] {
                "Resources\\Data\\Практика 2.2.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.2. Программирование на одном из процедурных языков (C#)"),
                "1. Работа со строковыми переменными.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 2.2.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.2. Программирование на одном из процедурных языков (C#)"),
                "2. Работа с данными типа множество.pdf"
            },
            #endregion

            #region Тема 2.3.
            new string[] {
                "Resources\\Data\\Практика 2.3.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "1. Организация и использование процедур.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 2.3.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "2. Организация и использование функций.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 2.3.3.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "3. Работа с файлом последовательного доступа.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 2.3.4.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 2.3. Процедуры и функции. Работа с файлами"),
                "4. Работа с файлом произвольного доступа.pdf"
            },
            #endregion
            #endregion

            #region Раздел 3.
            #region Тема 3.1.
            new string[] {
                "Resources\\Data\\Практика 3.1.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 3.1. Основные принципы объектно-ориентированного программирования"),
                "1. Изучение интегрированной среды разработчика.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 3.1.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 3.1. Основные принципы объектно-ориентированного программирования"),
                "2. Создание проекта с использованием компонентов для работы с текстом.pdf"
            },
            #endregion

            #region Тема 3.2.
            new string[] {
                "Resources\\Data\\Практика 3.2.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 3.2. Знакомство с одной из интегрированных сред разработчика"),
                "1. Создание простого проекта.pdf"
            },
            #endregion

            #region Тема 3.3.
            new string[] {
                "Resources\\Data\\Практика 3.3.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "1. Создание экземпляров класса. Объявление класса.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 3.3.2.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "2. Создание наследованного класса.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 3.3.3.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "3. Перегрузка методов.pdf"
            },
            new string[] {
                "Resources\\Data\\Практика 3.3.4.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 3.3. Этапы разработки приложения"),
                "4. Создание проекта с использованием кнопочных компонентов.pdf"
            },
            #endregion

            #region Тема 3.4.
            new string[] {
                "Resources\\Data\\Практика 3.4.1.pdf",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Практика}\\" +
                    "Тема 3.4. Визуальное событийно-управляемое программирование"),
                "1. Создание проекта с использованием компонентов стандартных диалогов и системы меню.pdf"
            },
            #endregion
            #endregion
            #endregion



            #region Тесты
            #region Раздел 1.
            new string[] {
                "Resources\\Data\\Типы данных.exe",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Тесты}\\" +
                    "Тестирования"),
                "Типы данных.exe"
            },
            new string[] {
                "Resources\\Data\\Языки программирования.exe",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 1\\" +
                    $"{AppInfo.FileCategory.Тесты}\\" +
                    "Тестирования"),
                "Языки программирования.exe"
            },
            #endregion

            #region Раздел 2.
            new string[] {
                "Resources\\Data\\Основные принципы алгоритмизации и программирования.exe",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Тесты}\\" +
                    "Тестирования"),
                "Основные принципы алгоритмизации и программирования.exe"
            },
            new string[] {
                "Resources\\Data\\Программирование на CSharp.exe",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Тесты}\\" +
                    "Тестирования"),
                "Программирование на CSharp.exe"
            },
            new string[] {
                "Resources\\Data\\Процедуры и функции. Работа с файлами.exe",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 2\\" +
                    $"{AppInfo.FileCategory.Тесты}\\" +
                    "Тестирования"),
                "Процедуры и функции. Работа с файлами.exe"
            },
            #endregion

            #region Раздел 3.
            new string[] {
                "Resources\\Data\\Интегрированные среды разработки и этапы разработки.exe",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Тесты}\\" +
                    "Тестирования"),
                "Интегрированные среды разработки и этапы разработки.exe"
            },
            new string[] {
                "Resources\\Data\\Основные понятия и принципы ООП.exe",
                Path.Combine(AppInfo.TextbookDataDirectoryPath,
                    "Раздел 3\\" +
                    $"{AppInfo.FileCategory.Тесты}\\" +
                    "Тестирования"),
                "Основные понятия и принципы ООП.exe"
            },
            #endregion
            #endregion
        };


        // Пароль для архива данных учебника
        private static readonly string ZipPasswordTextbookData = "testpassword";



        /// <summary>
        /// Удалить папку временных файлов приложения
        /// </summary>
        public static void DeleteTempFolder()
        {
            if (Directory.Exists(AppInfo.TempFolderPath))
            {
                Directory.Delete(AppInfo.TempFolderPath, true);
            }
        }

        /// <summary>
        /// Инициализируем хранилище приложения
        /// </summary>
        public static bool Initialize()
        {
            // Создаём папку приложения
            if (!Directory.Exists(AppInfo.FolderPath))
            {
                Directory.CreateDirectory(AppInfo.FolderPath);
            }
            // Создаём временную папку
            if (!Directory.Exists(AppInfo.TempFolderPath))
            {
                Directory.CreateDirectory(AppInfo.TempFolderPath);
            }


            // Проверяем наличие файла-метки, который указывает, что файлы уже извлечены
            string flagPath = Path.Combine(AppInfo.FolderPath, "initialized.flag");
            if (!File.Exists(flagPath))
            {
                // Если файл-метка не найден, значит, это первый запуск

                // Копируем в хранилище файлы из ресурсов приложения
                CopyResourceFilesToStorage();

                // Архивируем рабочую тетрадь
                var workbookPath = Path.Combine(AppInfo.FolderPath, "Workbook.docx");
                var workbookZipPath = Path.Combine(AppInfo.FolderPath, "Workbook.zip");
                Zip(workbookPath, workbookZipPath, true);

                // Архивируем директорию данных
                Zip(AppInfo.TextbookDataDirectoryPath, AppInfo.TextbookDataZipPath, true);

                // Создаем и записываем текст в файл-метку
                File.WriteAllText(flagPath, "Инициализация выполнена");
                return true;  // Хранилище только что инициализировано
            }
            else
            {
                return false;  // Хранилище уже было инициализировано
            }
        }

        /// <summary>
        /// Копируем файлы из папки ресурсов в хранилище данных приложения
        /// </summary>
        private static void CopyResourceFilesToStorage()
        {
            if (!Directory.Exists(AppInfo.FolderPath))
            {
                Initialize();
            }
            else
            {
                // Перебираем все файлы для копирования
                foreach (string[] fileData in resourceFiles)
                {
                    string directoryPath = fileData[1];  // Путь для сохранения файла

                    // Создаём все необходимые каталоги в пути
                    Directory.CreateDirectory(directoryPath);

                    // Формируем Uri для доступа к ресурсам
                    var uri = new Uri($"pack://application:,,,/{fileData[0]}");

                    // Открываем поток к ресурсу
                    var resourceInfo = Application.GetResourceStream(uri);
                    if (resourceInfo != null)
                    {
                        // Копируем содержимое ресурса в файл на диске
                        string fullFileName = Path.Combine(directoryPath, fileData[2]);  // Новое полное имя файла для сохранения
                        using (Stream resourceStream = resourceInfo.Stream)
                        using (FileStream fileStream = new FileStream(fullFileName, FileMode.Create, FileAccess.Write))
                        {
                            resourceStream.CopyTo(fileStream);
                        }
                    }
                    else
                    {
                        // Файл по каким-то причинам не найден
                    }
                }
            }
        }





        /// <summary>
        /// Архивирует директорию/файл
        /// </summary>
        /// <param name="sourcePath">Путь директории/файла</param>
        /// <param name="zipPath">Путь создаваемого архива</param>
        /// <param name="deleteSource">Нужно ли удалить директорию/файл после архивации</param>
        static void Zip(string sourcePath, string zipPath, bool deleteSource = false)
        {
            // Если директории/файла нет - ничего не делаем
            if (!Directory.Exists(sourcePath) && !File.Exists(sourcePath))
            {
                return;
            }

            // Проверяем, является ли переданный путь директорией или файлом
            bool isDirectory = Directory.Exists(sourcePath);

            using (FileStream fs = File.Create(zipPath))
            using (ZipOutputStream zipStream = new ZipOutputStream(fs))
            {
                // Если пароль не пустой - используем пароль для архива
                if (!string.IsNullOrEmpty(ZipPasswordTextbookData))
                {
                    zipStream.Password = ZipPasswordTextbookData;  // Устанавливаем пароль
                }
                zipStream.SetLevel(3);  // Уровень сжатия (0 - без сжатия, 9 - максимальное сжатие)

                // Если это директория, архивируем её содержимое
                if (isDirectory)
                {
                    // Добавляем директории в архив
                    foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
                    {
                        // Убираем корневой путь и добавляем "/"
                        string entryName = dirPath.Substring(sourcePath.Length + 1).Replace('\\', '/') + "/";
                        ZipEntry entry = new ZipEntry(entryName);  // Создаем запись для директории (с завершающим "/")
                        zipStream.PutNextEntry(entry);
                        zipStream.CloseEntry();  // Закрываем запись
                    }

                    // Архивируем все файлы из папки
                    foreach (string filePath in Directory.GetFiles(sourcePath, "*", SearchOption.AllDirectories))
                    {
                        // Убираем путь директории данных приложения
                        string entryName = filePath.Substring(sourcePath.Length + 1).Replace('\\', '/');
                        ZipEntry entry = new ZipEntry(entryName);  // Создаем запись для файла
                        zipStream.PutNextEntry(entry);

                        // Читаем файл и записываем его в архив
                        using (FileStream fileStream = File.OpenRead(filePath))
                        {
                            fileStream.CopyTo(zipStream);
                        }

                        zipStream.CloseEntry();  // Закрываем запись
                    }

                    // Удаляем директорию (если указано)
                    if (deleteSource)
                    {
                        Directory.Delete(sourcePath, true);
                    }
                }
                // Если это файл, архивируем его
                else
                {
                    string entryName = Path.GetFileName(sourcePath);  // Имя файла в архиве
                    ZipEntry entry = new ZipEntry(entryName);  // Создаем запись для файла
                    zipStream.PutNextEntry(entry);

                    // Читаем файл и записываем его в архив
                    using (FileStream fileStream = File.OpenRead(sourcePath))
                    {
                        fileStream.CopyTo(zipStream);
                    }

                    zipStream.CloseEntry();  // Закрываем запись

                    // Удаляем файл (если указано)
                    if (deleteSource)
                    {
                        File.Delete(sourcePath);
                    }
                }
            }
        }

        /// <summary>
        /// Разархивирует содержимое архива
        /// </summary>
        /// <param name="zipPath">Путь архива</param>
        /// <param name="directoryPath">Путь создаваемой директории/файла</param>
        /// <param name="deleteZip">Нужно ли удалить архив после разархивации</param>
        public static void Unzip(string zipPath, string directoryPath, bool deleteZip = false)
        {
            // Если архива нет - ничего нет
            if (!File.Exists(zipPath))
            {
                return;
            }

            using (FileStream fs = File.OpenRead(zipPath))
            using (ZipFile zipFile = new ZipFile(fs))
            {
                // Если пароль не пустой - используем пароль для архива
                if (!string.IsNullOrEmpty(ZipPasswordTextbookData))
                {
                    zipFile.Password = ZipPasswordTextbookData;
                }

                // Извлекаем файлы
                foreach (ZipEntry entry in zipFile)
                {
                    // Если это файл
                    if (entry.IsFile)
                    {
                        string outputPath = Path.Combine(directoryPath, entry.Name);  // Полное имя для распаковываемого файла
                        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));  // Создаём директории для файла

                        // Читаем файл и записываем его в новый файл
                        using (Stream zipStream = zipFile.GetInputStream(entry))
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            zipStream.CopyTo(fileStream);
                        }
                    }
                    else
                    {
                        Directory.CreateDirectory(entry.Name);  // Создаём директории
                    }
                }
            }

            // Удаляем архив (если указано)
            if (deleteZip)
            {
                File.Delete(zipPath);
            }
        }

        /// <summary>
        /// Разархивирует файл из архива
        /// </summary>
        /// <param name="fileZipPath">Полное имя файла в архиве</param>
        /// <param name="zipPath">Путь архива</param>
        /// <param name="directoryPath">Путь директории для разархивации</param>
        /// <returns></returns>
        public static string UnzipFile(string fileZipPath, string zipPath, string directoryPath, string targetFilePath = null)
        {
            // Если архива нет - возвращаем пустой список
            if (!File.Exists(zipPath))
            {
                return null;
            }

            using (FileStream fs = File.OpenRead(zipPath))
            using (ZipFile zipFile = new ZipFile(fs))
            {
                // Если пароль не пустой - используем пароль для архива
                if (!string.IsNullOrEmpty(ZipPasswordTextbookData))
                {
                    zipFile.Password = ZipPasswordTextbookData;
                }

                // Извлекаем файл из архива
                ZipEntry entry = zipFile.GetEntry(fileZipPath);
                if (entry != null)
                {
                    // Имя для файла
                    var fileName = targetFilePath == null
                        ? Path.GetFileName(entry.Name)
                        : targetFilePath;

                    // Полное имя распакованного файла (во временной папке)
                    string outputFilePath = Path.Combine(directoryPath, fileName);

                    // Читаем файл и записываем его в новый файл
                    using (Stream zipStream = zipFile.GetInputStream(entry))
                    using (FileStream fileStream = File.Create(outputFilePath))
                    {
                        zipStream.CopyTo(fileStream);
                    }
                    return outputFilePath;
                }
                else
                {
                    // Файл не найден в архиве
                    return null;
                }
            }
        }




        /// <summary>
        /// Получаем список путей поддиректорий в архиве
        /// </summary>
        /// <param name="zipPath">Путь до архива</param>
        /// <param name="targetDirectoryPath">Путь до директории, в которой нужной получить поддиректории</param>
        /// <returns>Список путей поддиректорий</returns>
        public static List<string> GetZipSubDirectoriesPaths(string zipPath, string targetDirectoryPath = null)
        {
            // Если архива нет - возвращаем пустой список
            if (!File.Exists(zipPath))
            {
                return null;
            }

            // Убедимся, что путь папки заканчивается на "/"
            if (targetDirectoryPath != null)
            {
                targetDirectoryPath = targetDirectoryPath.Replace("\\", "/");  // Приводим путь к формату

                // Удаляем "/" на конце, если есть
                if (targetDirectoryPath.EndsWith("/"))
                {
                    targetDirectoryPath = targetDirectoryPath.Remove(targetDirectoryPath.Length - 1);
                }
            }


            // Список путей поддиректорий
            var subDirectoriesPaths = new List<string>();

            // Читаем архив
            using (FileStream fs = File.OpenRead(zipPath))
            using (ZipFile zipFile = new ZipFile(fs))
            {
                // Пропускаем записи, которые не соответствуют targetDirectoryPath (если есть)
                foreach (ZipEntry entry in zipFile)
                {
                    // Если директория
                    if (entry.IsDirectory)
                    {
                        var dirName = entry.Name.Replace("\\", "/").Remove(entry.Name.Length - 1);  // Приводим имя к формату

                        // Если указана директория для поиска, но полное имя текущей директории находится не в директории поиска
                        if (targetDirectoryPath != null && !dirName.StartsWith(targetDirectoryPath + "/"))
                        {
                            continue;
                        }

                        // Удаляем путь до целевой папки, если targetDirectoryPath указан
                        string relativePath = targetDirectoryPath != null
                            ? dirName.Substring(targetDirectoryPath.Length + 1)
                            : dirName;

                        // Берём только директории верхнего уровня
                        if (!relativePath.Contains("/"))
                        {
                            subDirectoriesPaths.Add(dirName);
                        }
                    }
                }
            }

            return subDirectoriesPaths;
        }

        /// <summary>
        /// Получаем список путей файлов в директории архива
        /// </summary>
        /// <param name="zipPath">Путь до архива</param>
        /// <param name="targetDirectoryPath">Путь до директории, в которой нужной получить файлы</param>
        /// <returns>Список путей файлов</returns>
        public static List<string> GetZipFilesPaths(string zipPath, string targetDirectoryPath = null)
        {
            // Если архива нет - возвращаем пустой список
            if (!File.Exists(zipPath))
            {
                return null;
            }

            // Убедимся, что путь папки заканчивается на "/"
            if (targetDirectoryPath != null && !targetDirectoryPath.EndsWith("/"))
            {
                targetDirectoryPath += "/";
            }


            var filesPaths = new List<string>();  // Список путей файлов

            // Читаем архив
            using (FileStream fs = File.OpenRead(zipPath))
            using (ZipFile zipFile = new ZipFile(fs))
            {
                // Перебираем все файлы и директории в архиве
                foreach (ZipEntry entry in zipFile)
                {
                    // Если не директория и путь до файла начинается с указанной директории
                    if (!entry.IsDirectory && entry.Name.StartsWith(targetDirectoryPath))
                    {
                        // Удаляем путь до целевой папки
                        string relativePath = entry.Name.Substring(targetDirectoryPath.Length);

                        // Берём только директории верхнего уровня
                        if (!relativePath.Contains("/"))
                        {
                            filesPaths.Add(entry.Name);
                        }
                    }
                }
            }

            return filesPaths;
        }
    }
}
