using Master_Pоl.Models;
using Microsoft.EntityFrameworkCore;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace Master_Pоl.ViewModels
{
    internal class PartnersVM : ViewModelBase
    {
        /// <summary>
        /// Список партнёров.
        /// </summary>
        private List<Partner> _listPartner;

        /// <summary>
        /// Свойство для получения и установки списка партнёров.
        /// Изменения отслеживаются с помощью механизма уведомлений (RaiseAndSetIfChanged).
        /// </summary>
        public List<Partner> ListPartner { get => _listPartner; set => this.RaiseAndSetIfChanged(ref _listPartner, value); }

        /// <summary>
        /// Конструктор, инициализирующий список партнёров с их связанными данными.
        /// Также создаёт команду для редактирования партнёра.
        /// </summary>
        public PartnersVM()
        {
            _listPartner = MainWindowViewModel.myConnectian.Partners
                .Include(x => x.TypePartnerNavigation)
                .Include(x => x.PartnersProducts).ThenInclude(x => x.ProductNavigation)
                .ToList();

            EditPartnerCommand = ReactiveCommand.Create<int>(toPageEdit);
        }

        /// <summary>
        /// Выбранный партнёр.
        /// </summary>
        private Partner _selectedPartner;

        /// <summary>
        /// Свойство для получения и установки выбранного партнёра.
        /// Изменения отслеживаются с помощью механизма уведомлений (RaiseAndSetIfChanged).
        /// </summary>
        public Partner SelectedPartner
        {
            get => _selectedPartner;
            set => this.RaiseAndSetIfChanged(ref _selectedPartner, value);
        }

        /// <summary>
        /// Команда для перехода к редактированию партнёра.
        /// </summary>
        public ReactiveCommand<int, Unit> EditPartnerCommand { get; }

        /// <summary>
        /// Метод для перехода на страницу редактирования партнёра.
        /// </summary>
        /// <param name="id">Идентификатор партнёра.</param>
        public void toPageEdit(int id)
        {
            MainWindowViewModel.Instance.PageContent = new AddEditView(id);
        }

        /// <summary>
        /// Метод для перехода на страницу добавления нового партнёра.
        /// </summary>
        public void toPageAdd()
        {
            MainWindowViewModel.Instance.PageContent = new AddEditView();
        }

        /// <summary>
        /// Метод для перехода на страницу просмотра истории реализации продукции партнёром.
        /// </summary>
        /// <param name="id">Идентификатор партнёра.</param>
        public void toPagePartnerProductView(int id)
        {
            MainWindowViewModel.Instance.PageContent = new PartnerProductView(id);
        }
    }
}
