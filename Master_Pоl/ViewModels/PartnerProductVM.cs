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
    class PartnerProductVM : ViewModelBase
    {
        List<PartnersProduct> _listPartnersProducts;

        public List<PartnersProduct> ListPartnersProducts { get => _listPartnersProducts; set => this.RaiseAndSetIfChanged(ref _listPartnersProducts, value); }
        public string HeadPage { get => _headPage; set => this.RaiseAndSetIfChanged(ref _headPage, value); }

        string _headPage;
        public PartnerProductVM(int id)
        {            
            _listPartnersProducts = MainWindowViewModel.myConnectian.PartnersProducts
                .Include(x => x.PartnerNavigation)
                .Include(x => x.ProductNavigation)
                .Where(x => x.Partner == id)
                .ToList();

            _headPage = $"Страница истории | История реализации продукции {_listPartnersProducts.FirstOrDefault(x => x.Partner == id).PartnerNavigation.Title}";
        }

        public void toBackPartnersView()
        {
            MainWindowViewModel.Instance.PageContent = new PartnersView();
        }
    }
}
