using Master_Pоl.Models;
using Microsoft.EntityFrameworkCore;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Master_Pоl.ViewModels
{
    internal class PartnerProductVM : ViewModelBase
    {
        /// <summary>
        /// Список продукции партнёров.
        /// </summary>
        List<PartnersProduct> _listPartnersProducts;

        /// <summary>
        /// Свойство для получения и установки списка продукции партнёров.
        /// Изменения отслеживаются с помощью механизма уведомлений (RaiseAndSetIfChanged).
        /// </summary>
        public List<PartnersProduct> ListPartnersProducts { get => _listPartnersProducts; set => this.RaiseAndSetIfChanged(ref _listPartnersProducts, value); }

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
        /// Конструктор, инициализирующий список продукции партнёров на основе переданного идентификатора.
        /// Также формируется заголовок страницы с названием партнёра.
        /// </summary>
        /// <param name="id">Идентификатор партнёра.</param>
        public PartnerProductVM(int id)
        {            
            _listPartnersProducts = MainWindowViewModel.myConnectian.PartnersProducts
                .Include(x => x.PartnerNavigation)
                .Include(x => x.ProductNavigation)
                .Where(x => x.Partner == id)
                .ToList();

            _headPage = $"Страница истории | История реализации продукции {_listPartnersProducts.FirstOrDefault(x => x.Partner == id).PartnerNavigation.Title}";
        }

        /// <summary>
        /// Метод для возврата к представлению списка партнёров.
        /// </summary>
        public void toBackPartnersView()
        {
            MainWindowViewModel.Instance.PageContent = new PartnersView();
        }
    }
}
