using Master_Pоl.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Master_Pоl.ViewModels
{
    internal class AddEditVM : ViewModelBase
    {
        /// <summary>
        /// Заголовок страницы.
        /// </summary>
        string _headPage;

        /// <summary>
        /// Свойство для получения и установки заголовка страницы.
        /// Изменения отслеживаются с помощью механизма уведомлений (RaiseAndSetIfChanged).
        /// </summary>
        public string HeadPage { get => _headPage; set => this.RaiseAndSetIfChanged(ref _headPage, value); }

        /// <summary>
        /// Название кнопки (Добавить/Сохранить изменения).
        /// </summary>
        string _nameBT;

        /// <summary>
        /// Свойство для получения и установки текста кнопки.
        /// Изменения отслеживаются с помощью механизма уведомлений (RaiseAndSetIfChanged).
        /// </summary>
        public string NameBT { get => _nameBT; set => this.RaiseAndSetIfChanged(ref _nameBT, value); }

        /// <summary>
        /// Объект партнёра, который создаётся или редактируется.
        /// </summary>
        Partner? _newPartner;

        /// <summary>
        /// Свойство для получения и установки объекта партнёра.
        /// Изменения отслеживаются с помощью механизма уведомлений (RaiseAndSetIfChanged).
        /// </summary>
        public Partner? NewPartner { get => _newPartner; set => this.RaiseAndSetIfChanged(ref _newPartner, value); }

        /// <summary>
        /// Список типов партнёров, полученный из базы данных.
        /// </summary>
        public List<TypesPartner> ListTypesPartner => MainWindowViewModel.myConnectian.TypesPartners.ToList();

        /// <summary>
        /// Поле для хранения ИНН партнёра.
        /// </summary>
        string _inn = "";

        /// <summary>
        /// Свойство для получения и установки ИНН партнёра.
        /// Изменения отслеживаются с помощью механизма уведомлений (RaiseAndSetIfChanged).
        /// </summary>
        public string Inn { get => _inn; set => this.RaiseAndSetIfChanged(ref _inn, value); }

        /// <summary>
        /// Сообщение об ошибке или уведомление.
        /// </summary>
        string Messege;

        /// <summary>
        /// Выбранный рейтинг партнёра.
        /// </summary>
        private string _selectedRating = null;

        /// <summary>
        /// Список доступных рейтингов.
        /// </summary>
        public List<string> Rating { get; } = new() { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10"};

        /// <summary>
        /// Свойство для получения и установки рейтинга партнёра.
        /// Если рейтинг не выбран, возвращается сообщение "Выберите рейтинг:".
        /// </summary>
        public string SelectedRating
        {
            get
            {
                if (_selectedRating == null) return "Выберите рейтинг:";
                else return _selectedRating;
            }
            set => this.RaiseAndSetIfChanged(ref _selectedRating, value);
        }

        /// <summary>
        /// Конструктор для создания нового партнёра.
        /// Устанавливает заголовок страницы и текст кнопки.
        /// </summary>
        public AddEditVM()
        {
            _headPage = "Страница добавления | Добавление партнёра";
            _nameBT = "Добавить";

            _newPartner = new Partner() { TypePartnerNavigation = new TypesPartner() };
        }

        /// <summary>
        /// Конструктор для редактирования существующего партнёра.
        /// Загружает данные партнёра из базы данных.
        /// </summary>
        /// <param name="id">Идентификатор редактируемого партнёра.</param>
        public AddEditVM(int id)
        {
            _headPage = "Страница редактирования | Редактирование партнёра";
            _nameBT = "Сохранить изменения";

            _newPartner = MainWindowViewModel.myConnectian.Partners
                .Include(x => x.TypePartnerNavigation)
                .Include(x => x.PartnersProducts).ThenInclude(x => x.ProductNavigation)
                .FirstOrDefault(x => x.IdPartner == id);

            SelectedRating = NewPartner.Rating.ToString();
            Inn = NewPartner.Inn.ToString();
        }

        /// <summary>
        /// Метод для возврата к представлению списка партнёров.
        /// </summary>
        public void toBackPartnersView()
        {
            MainWindowViewModel.Instance.PageContent = new PartnersView();
        }

        /// <summary>
        /// Метод для сохранения информации о партнёре.
        /// Проверяет корректность введённых данных и сохраняет их в базе данных.
        /// </summary>
        public async void Save()
        {
            try
            {
                bool isValidInn = true, isValidPhone = true, isValidEmail = true, isValidFields = true;
                Regex regInn = new Regex(@"^[0-9]{10}$");
                Regex regPhone = new Regex(@"^[0-9]{3} [0-9]{3} [0-9]{2} [0-9]{2}$");
                Regex regEmail = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

                // Проверка заполнения всех полей
                if (NewPartner.Title == null || NewPartner.PartnerLegalAddress == null || NewPartner.Director == null || Inn == ""
                    || NewPartner.Phone == null || NewPartner.Email == null || NewPartner.TypePartnerNavigation.IdType == 0 || _selectedRating == null)
                {
                    isValidFields = false;
                    Messege = "Все поля должны быть заполнены!";
                    ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                }
                else
                {
                    // Проверка корректности ИНН
                    if (!regInn.IsMatch(Inn))
                    {
                        isValidInn = false;
                        Messege = "Введён неверный формат ИНН, должно быть только 10 цифр!";
                        ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                    }

                    // Проверка корректности номера телефона
                    if (!regPhone.IsMatch(NewPartner.Phone))
                    {
                        isValidPhone = false;
                        Messege = "Введён неверный формат телефона, преемлем следущий формат: *** *** ** **, вместо * должны быть целые цифры!";
                        ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                    }
                    
                    // Проверка корректности email
                    if (!regEmail.IsMatch(NewPartner.Email))
                    {
                        isValidEmail = false;
                        Messege = "Введён неверный формат email. Пожалуйста, введите email в формате example@domain.com!";
                        ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                    }
                }                

                if(isValidInn != true || isValidPhone != true || isValidEmail != true || isValidFields != true)
                {
                    Messege = "Проверьте что все данные корректны!";
                    ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                }
                else
                {
                    if (NewPartner.IdPartner == 0)
                    {
                        MainWindowViewModel.myConnectian.Partners.Add(NewPartner);
                    }
                    NewPartner.Inn = long.Parse(Inn);
                    NewPartner.Rating = int.Parse(SelectedRating);
                    MainWindowViewModel.myConnectian.SaveChanges();

                    Messege = NameBT == "Добавить"
                    ? $"Добавлен партнёр {NewPartner.Title}!"
                    : $"Изменения для партнёра {NewPartner.Title} сохранены!";

                    await MessageBoxManager.GetMessageBoxStandard("Уведомление", Messege, ButtonEnum.Ok).ShowAsync();

                    MainWindowViewModel.Instance.PageContent = new PartnersView();                    
                }
            }
            catch (DbUpdateException dbEx)
            {
                foreach (var entry in dbEx.Entries)
                {
                    Console.WriteLine($"Ошибка при обновлении {entry.Entity.GetType().Name} в состоянии {entry.State}.");
                }
                await MessageBoxManager.GetMessageBoxStandard("Ошибка при обновлении БД", dbEx.InnerException?.Message ?? dbEx.Message, ButtonEnum.Ok).ShowAsync();
            }
        }
    }
}
