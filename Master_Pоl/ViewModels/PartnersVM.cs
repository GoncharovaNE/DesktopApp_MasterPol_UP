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
        List<Partner> _listPartner;

        public List<Partner> ListPartner { get => _listPartner; set => this.RaiseAndSetIfChanged(ref _listPartner, value); }

        public PartnersVM()
        {
            _listPartner = MainWindowViewModel.myConnectian.Partners
                .Include(x => x.TypePartnerNavigation)
                .Include(x => x.PartnersProducts).ThenInclude(x => x.ProductNavigation)
                .ToList();

            EditPartnerCommand = ReactiveCommand.Create<int>(toPageEdit);
        }

        private Partner _selectedPartner;
        public Partner SelectedPartner
        {
            get => _selectedPartner;
            set => this.RaiseAndSetIfChanged(ref _selectedPartner, value);
        }
        public ReactiveCommand<int, Unit> EditPartnerCommand { get; }
        public void toPagePartnerProductView(int id)
        {
            MainWindowViewModel.Instance.PageContent = new PartnerProductView(id);
        }
        public void toPageAdd()
        {
            MainWindowViewModel.Instance.PageContent = new AddEditView();
        }

        public void toPageEdit(int id)
        {
            MainWindowViewModel.Instance.PageContent = new AddEditView(id);
        }
    }
}
