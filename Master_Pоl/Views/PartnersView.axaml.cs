using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Master_Pоl.Models;
using Master_Pоl.ViewModels;

namespace Master_Pоl;

public partial class PartnersView : UserControl
{
    public PartnersView()
    {
        InitializeComponent();
        DataContext = new PartnersVM();
    }

    private void OnPartnerSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is PartnersVM vm && e.AddedItems.Count > 0 && e.AddedItems[0] is Partner partner)
        {
            vm.ToPageEdit(partner.IdPartner);
        }
    }
}