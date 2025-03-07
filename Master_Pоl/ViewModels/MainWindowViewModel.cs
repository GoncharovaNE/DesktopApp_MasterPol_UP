using Avalonia.Controls;
using ReactiveUI;
using System;
using Master_Pоl.Views;
using Master_Pоl.Models;

namespace Master_Pоl.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public static MainWindowViewModel Instance;

        public static _43pGoncharovaUpContext myConnectian = new _43pGoncharovaUpContext();
        //public static PostgresContext myConnectian = new PostgresContext();

        public MainWindowViewModel()
        {
            Instance = this;
        }

        UserControl _PageContent = new PartnersView();

        public UserControl PageContent { get => _PageContent; set => this.RaiseAndSetIfChanged(ref _PageContent, value); }
    }
}
