using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Master_Pоl.ViewModels;

namespace Master_Pоl;

public partial class AddEditView : UserControl
{
    public AddEditView()
    {
        InitializeComponent();
        DataContext = new AddEditVM();
    }

    public AddEditView(int id)
    {
        InitializeComponent();
        DataContext = new AddEditVM(id);
    }
}