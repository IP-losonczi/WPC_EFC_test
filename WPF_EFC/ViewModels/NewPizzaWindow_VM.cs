using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace WPF_EFC.ViewModels {
    partial class NewPizzaWindow_VM : ObservableObject {

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string price;

        [RelayCommand]
        internal void OkClick() {
            CloseDialog(true);
           
        }

        [RelayCommand]
        internal void CancelClick() {
            CloseDialog(false);

        }

        public Action<bool?>? CloseDialog { get; set; }
       
    }
}
