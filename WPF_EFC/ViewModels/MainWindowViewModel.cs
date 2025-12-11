using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using WPF_EFC.Data;
using WPF_EFC.Models;
using WPF_EFC.Views;

namespace WPF_EFC.ViewModels {
    partial class MainWindowViewModel : ObservableObject {

        [ObservableProperty]
        private bool hasSelectedPizza;
        
        [ObservableProperty]
        private bool hasPizza;

        [ObservableProperty]
        private string info;

        [ObservableProperty]
        private ObservableCollection<Product> pizzas = new();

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


        [RelayCommand]
        internal void refreshData() {
            ContosoPizzaContext context = new();

            var records = from rec in context.Products
                          select rec;

            foreach(var item in records) {
                Pizzas.Add((Product)item);
            }

            HasPizza = Pizzas.Count>0;

        }

        [RelayCommand]
        internal void saveChanges() {
            using(var cotext = new ContosoPizzaContext()) {
               // var products = ContextBoundObject.
            }
        }
    }

}

