using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WPF_EFC.Views;

namespace WPF_EFC.ViewModels {
    partial class MainWindowViewModel : ObservableObject {
        

        [ObservableProperty]
        private string info;

        [RelayCommand]
        internal void newPizza() {
            Info += "|";
            newPizzaWindow w = new newPizzaWindow();            
            w.ShowDialog();
            Info = w.DialogResult?.ToString();

            
        }

    }

}

