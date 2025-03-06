using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Master_Pоl.ViewModels;

namespace Master_Pоl;

public partial class PartnerProductView : UserControl
{
    public PartnerProductView(int id)
    {
        InitializeComponent();
        DataContext = new PartnerProductVM(id);
    }
}