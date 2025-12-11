using System.Windows;
using System.Windows.Controls;
using WPF_EFC.ViewModels;

namespace WPF_EFC
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new MainWindowViewModel();
        }

        private void PizzaGridColen(object sender, DataGridAutoGeneratingColumnEventArgs e) {
            if (e.PropertyName == "Name") {
                e.Column.Header = "Név";
            }
            if(e.PropertyName == "Price") {
                e.Column.Header = "Ár";
            }

        }
    }
}