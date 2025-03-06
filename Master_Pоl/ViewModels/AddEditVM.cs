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
    class AddEditVM : ViewModelBase
    {

        string _headPage;
        public string HeadPage { get => _headPage; set => this.RaiseAndSetIfChanged(ref _headPage, value); }

        string _nameBT;
        public string NameBT { get => _nameBT; set => this.RaiseAndSetIfChanged(ref _nameBT, value); }       

        Partner? _newPartner;
        public Partner? NewPartner { get => _newPartner; set => this.RaiseAndSetIfChanged(ref _newPartner, value); }

        public List<TypesPartner> ListTypesPartner => MainWindowViewModel.myConnectian.TypesPartners.ToList();

        string _inn = "";
        public string Inn { get => _inn; set => this.RaiseAndSetIfChanged(ref _inn, value); }

        string Messege;

        private string _selectedRating = null;

        public List<string> Rating { get; } = new() { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10"};

        public string SelectedRating
        {
            get
            {
                if (_selectedRating == null) return "Выберите рейтинг:";
                else return _selectedRating;
            }
            set => this.RaiseAndSetIfChanged(ref _selectedRating, value);
        }

        public AddEditVM()
        {
            _headPage = "Страница добавления | Добавление партнёра";
            _nameBT = "Добавить";

            _newPartner = new Partner() { TypePartnerNavigation = new TypesPartner() };
        }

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

        public void toBackPartnersView()
        {
            MainWindowViewModel.Instance.PageContent = new PartnersView();
        }

        
        public async void Save()
        {
            try
            {
                bool flag1 = true, flag2 = true, flag3 = true, flag4 = true;
                Regex regInn = new Regex(@"^[0-9]{10}$");
                Regex regPhone = new Regex(@"^[0-9]{3} [0-9]{3} [0-9]{2} [0-9]{2}$");
                Regex regEmail = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
                if (NewPartner.Title == null || NewPartner.PartnerLegalAddress == null || NewPartner.Director == null || Inn == ""
                    || NewPartner.Phone == null || NewPartner.Email == null || NewPartner.TypePartnerNavigation.IdType == 0 || _selectedRating == null)
                {
                    flag4 = false;
                    Messege = "Все поля должны быть заполнены!";
                    ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                }
                else
                {
                    if (!regInn.IsMatch(Inn))
                    {
                        flag1 = false;
                        Messege = "Введён неверный формат ИНН, должно быть только 10 цифр!";
                        ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                    }
                    if (!regPhone.IsMatch(NewPartner.Phone))
                    {
                        flag2 = false;
                        Messege = "Введён неверный формат телефона, преемлем следущий формат: *** *** ** **, вместо * должны быть целые цифры!";
                        ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                    }
                    if (!regEmail.IsMatch(NewPartner.Email))
                    {
                        flag3 = false;
                        Messege = "Введён неверный формат email. Пожалуйста, введите email в формате example@domain.com!";
                        ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Внимание! Некорректные данные!", Messege, ButtonEnum.Ok).ShowAsync();
                    }
                }                
                if(flag1 != true || flag2 != true || flag3 != true || flag4 != true)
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
                    if (NameBT == "Добавить")
                    {
                        Messege = $"Добавлен партнёр {NewPartner.Title}!";
                        ButtonResult result2 = await MessageBoxManager.GetMessageBoxStandard("Сообщение с уведомлением о добавлении!", Messege, ButtonEnum.Ok).ShowAsync();
                    }
                    else if (NameBT == "Сохранить изменения")
                    {
                        Messege = $"Изменения о партнёре {NewPartner.Title} сохранены!";
                        ButtonResult result3 = await MessageBoxManager.GetMessageBoxStandard("Сообщение с уведомлением об изменениях!", Messege, ButtonEnum.Ok).ShowAsync();                        
                    }
                    MainWindowViewModel.Instance.PageContent = new PartnersView();                    
                }
            }
            catch (DbUpdateException dbEx)
            {
                foreach (var entry in dbEx.Entries)
                {
                    Console.WriteLine($"Entity of type {entry.Entity.GetType().Name} in state {entry.State} caused the error.");
                }
                await MessageBoxManager.GetMessageBoxStandard("Ошибка при добавлении в БД", dbEx.InnerException?.Message ?? dbEx.Message, ButtonEnum.Ok).ShowAsync();
            }
        }
    }
}
