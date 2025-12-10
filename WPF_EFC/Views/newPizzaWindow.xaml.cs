using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WPF_EFC.ViewModels;

namespace WPF_EFC.Views {
    /// <summary>
    /// Interaction logic for newPizzaWindow.xaml
    /// </summary>
    public partial class newPizzaWindow : Window {
        public newPizzaWindow() {
            InitializeComponent();

            var vm = new NewPizzaWindow_VM();

            vm.CloseDialog = delegate (bool? result)
            {
                this.DialogResult = result;
            };

            this.DataContext = vm;

        }
    }
}
