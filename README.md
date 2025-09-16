<h1>Десктопное приложение "Мастер пол"</h1>

# Описание
<p><img src="image.png" width="70%"></p>

Данный проект реализовывает десктопное приложение предназначен компании "Мастер пол" для обеспечения удобного доступа к списку партнёров компании для эффективного взаимодействия с ними и контроля их работы. Приложение предоставляет функции добавления и редактирования партнёра, а также вывод истории реализации продукции каждого парнёра.

# Технологии и инструменты разработки

Приложение было создано с использованием следующих технологий и инструментов:

- **Язык программирования**: C#
- **IDE**: Visual Studio
- **Framework**: Avalonia UI
- **UI-библиотека**: ReactiveUI
- **Архитектурный шаблон**: MVVM (Model-View-ViewModel)
- **ORM для работы с базой данных**: Entity Framework Core 
- **База данных**: PostgreSQL 
- **Язык разметки**: XAML 
- **Менеджер пакетов для .NET**: NuGet 

# Особенности проекта

### **Особенности**:
- Была разработана DLL-библиотека с целью обеспечить одинаковый расчёт количества материала, требуемого для производства продукции.
- Если в качестве параметров метода будут указаны несуществующие типы продукции, материалов или другие неподходящие данные, то метод будет возвращать -1, тем самым обрабатывая возможные возникновения ошибок. 
- Также для данной DLL-библиотеки было разработано 15 модульных тестов.

Пример кода с методом реализации DLL-библиотеки представлен ниже:

    namespace LibraryForCalculatingAmountOfMaterial
    {
        public class MethodForCalculatingAmountOfMaterial
        {
            public List<(int id, double coef)> ProductCoefficients = new List<  (int id, double coef)>();
            public List<(int id, double defectRates)> MaterialDefectRates = new     List<(int id, double defectRates)>();

            public MethodForCalculatingAmountOfMaterial()
            {
                ProductCoefficients.Add((1, 2.35));
                ProductCoefficients.Add((2, 5.15));
                ProductCoefficients.Add((3, 4.34));
                ProductCoefficients.Add((4, 1.5));

                MaterialDefectRates.Add((1, 0.1));
                MaterialDefectRates.Add((2, 0.95));
                MaterialDefectRates.Add((3, 0.28));
                MaterialDefectRates.Add((4, 0.55));
                MaterialDefectRates.Add((5, 0.34));
            }

            public static int CalculatingAmountOfMaterial(int IdTypeProduct,    int IdTypeMaterial, int CountProduct, double param1, double param2)
            {
                MethodForCalculatingAmountOfMaterial mc = new   MethodForCalculatingAmountOfMaterial();

                if (CountProduct <= 0 || param1 <= 0 || param2 <= 0)
                {
                    return -1;
                }

                var product = mc.ProductCoefficients.Find(x => x.id ==  IdTypeProduct);
                var material = mc.MaterialDefectRates.Find(x => x.id ==     IdTypeMaterial);

                if (product == default || material == default)
                {
                    return -1;            
                }

                double productCoefficient = product.coef;
                double materialDefectRate = material.defectRates;

                double materialForProduct = param1 * param2 *   productCoefficient;
                double totalMaterial = materialForProduct * CountProduct * (1 +     materialDefectRate);

                return checked((int)Math.Ceiling(totalMaterial));
            }
        }
    }

# Начало работы

Чтобы начать работать с проектом, размещённым на Gogs, следуйте этим шагам и условиям:

## Необходимые условия

Перед запуском приложения убедитесь, что ваш локальный компьютер соответствует следующим требованиям:

1. Операционная система

   - Windows 10 или выше
   - macOS 10.14 (Mojave) или выше
   - Linux (с поддержкой необходимых библиотек)

2. Процессор

   - Минимум: 2 ядра
   - Рекомендуется: 4 ядра или больше для оптимальной работы

3. Оперативная память

   - Минимум: 4 ГБ
   - Рекомендуется: 8 ГБ или больше, особенно для ресурсовёмких приложений

4. Место на диске

   - Минимум: 1 ГБ свободного места для установки приложения и зависимостей
   - Рекомендуется: 5 ГБ и более для хранения всех необходимых компонентов и данных
5. Программа-архиватор для распоковки архиватора (на выбор)
    - WinRAR
    - 7-Zip
6. Доступ к интернету для загрузки информации из базы данных

## Установка

- **Откройте** один из браузеров: _Chrome_, _Opera_, _MicrosoftEdge_
- **Перейдите** на сайт по ссылке: **[https://github.com/GoncharovaNE/DesktopApp_MasterPol_UP.git](https://github.com/GoncharovaNE/DesktopApp_MasterPol_UP.git)**

- **Скачайте** архивный файл (ZIP):
<p><img src="image-1.png" width="30%"></p>

- **Разархивируйте** скаченный файл, найдя файл **Master_Pоl.exe** в папке **net8.0** в архиве **bin** (его тоже нужно будет разархивировать) по следующему пути: **43P_Goncharova_UP >  bin > Debug > net8.0**, запустите приложение нажав два раза на файл **Master_Pоl.exe**.

## Авторы
- **Гончарова Надежда** - главный разработчик - [Профиль с другими проектами](https://github.com/GoncharovaNE)

