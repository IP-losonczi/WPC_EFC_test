using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WPF_EFC.Data;
using WPF_EFC.Models;
using WPF_EFC.Views;

namespace WPF_EFC.ViewModels {
    partial class MainWindowViewModel : ObservableObject {
        

        [ObservableProperty]
        private string info;

        [RelayCommand]
        internal void newPizza() {     
            newPizzaWindow w = new newPizzaWindow();            
            w.ShowDialog();
            Info = w.DialogResult?.ToString();

            if((bool)w.DialogResult) {

                ContosoPizzaContext context = new ContosoPizzaContext();

                Product newPizza = new Product(){
                    Name = "TesztNev",
                    Price = Convert.ToDecimal(10.10)
                };

                context.Add(newPizza);  //Nem kell a context.Products.Add(newPizza) mert automatikusan tudja melyik típus!

                context.SaveChanges();

            }

            
        }

    }

}

