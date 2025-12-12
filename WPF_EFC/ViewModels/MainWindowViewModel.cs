using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Controls;
using WPF_EFC.Data;
using WPF_EFC.Models;
using WPF_EFC.Views;

namespace WPF_EFC.ViewModels {
    partial class MainWindowViewModel : ObservableObject {

        [ObservableProperty]
        private bool hasSelectedPizza;

        [ObservableProperty]
        private Product selectedPizza;

        partial void OnSelectedPizzaChanged(Product pizza) {
            //az MVVM toolkit létrehoz egy ilyen nevű eseményt a prop deklarációja miatt.
            //Ezt csak ki kell egészíteni itt, hogy triggerelje a HasSelectPizza propot.
            HasSelectedPizza = (pizza != null) ? true : false;
            Info = pizza.ToString();
        }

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
                using (var context = new ContosoPizzaContext()) {
                    var selection = from x in context.Products
                                     where x.Id == SelectedPizza.Id
                                     select x;
                    var pizzaToMod = selection.FirstOrDefault();
                    pizzaToMod.Name = SelectedPizza.Name;
                    pizzaToMod.Price = SelectedPizza.Price;

                    context.SaveChanges();

                }
            }
        }
    }

}

