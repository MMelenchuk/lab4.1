using System.Collections.ObjectModel;
using lab4._1.Helper;
using lab4._1.Model;
using lab4._1.View;
using System.Windows.Input;

namespace lab4._1.ViewModel
{
    public class MainViewModel
    {
        public RelayCommand OpenEmployeesCommand { get; set; }
        public RelayCommand OpenRolesCommand { get; set; }

        public ObservableCollection<Role> Roles { get; set; }
        public PersonViewModel PersonVM { get; set; } // Добавляем свойство для PersonViewModel

        public MainViewModel()
        {
            // Инициализация списка должностей
            Roles = new ObservableCollection<Role>
            {
                new Role(1, "Директор"),
                new Role(2, "Бухгалтер"),
                new Role(3, "Менеджер")
            };

            // Создаем PersonViewModel один раз и сохраняем его
            PersonVM = new PersonViewModel(Roles);

            OpenEmployeesCommand = new RelayCommand(obj =>
            {
                WindowEmployee winEmp = new WindowEmployee(Roles);
                winEmp.DataContext = PersonVM; // Используем сохраненный PersonVM
                winEmp.ShowDialog();
            });

            OpenRolesCommand = new RelayCommand(obj =>
            {
                WindowRole winRole = new WindowRole();
                winRole.DataContext = new RoleViewModel(Roles);
                winRole.ShowDialog();
            });
        }
    }
}