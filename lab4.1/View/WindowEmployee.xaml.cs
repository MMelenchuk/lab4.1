using System.Collections.ObjectModel;
using System.Windows;
using lab4._1.Model;
using lab4._1.ViewModel;

namespace lab4._1.View
{
    public partial class WindowEmployee : Window
    {
        public WindowEmployee(ObservableCollection<Role> roles)
        {
            InitializeComponent();
        }
    }
}