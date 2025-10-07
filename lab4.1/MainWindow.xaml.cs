using System.Windows;
using lab4._1.ViewModel;

namespace lab4._1
{
    public partial class MainWindow : Window
    {
        public MainViewModel VM { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            VM = new MainViewModel();
            DataContext = VM;
        }
    }
}
