using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using lab4._1.Helper;
using lab4._1.Model;
using lab4._1.View;

namespace lab4._1.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        readonly string path = @"..\..\DataModels\RoleData.json"; string _jsonRoles = String.Empty;
        public string Error { get; set; }

        private Role _selectedRole;

        public Role SelectedRole
        {
            get { return _selectedRole; }
            set
            {
                _selectedRole = value;
                OnPropertyChanged("SelectedRole");
                EditRole.CanExecute(true);
            }
        }

        public ObservableCollection<Role> ListRole { get; set; }

        public RoleViewModel()
        {
            ListRole = LoadRole();
        }

        public RoleViewModel(ObservableCollection<Role> roles)
        {
            ListRole = roles;
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var r in this.ListRole)
            {
                if (max < r.Id)
                {
                    max = r.Id;
                }
            }
            return max;
        }

        #region Команды для должностей

        private RelayCommand _addRole;
        public RelayCommand AddRole
        {
            get
            {
                return _addRole ??
                    (_addRole = new RelayCommand(obj =>
                    {
                        WindowNewRole wnRole = new WindowNewRole
                        {
                            Title = "Новая должность",
                        };

                        int maxIdRole = MaxId() + 1;
                        Role role = new Role { Id = maxIdRole };
                        wnRole.DataContext = role;

                        if (wnRole.ShowDialog() == true)
                        {
                            ListRole.Add(role);
                            SaveChanges(ListRole);
                        }

                        SelectedRole = role;
                    }));
            }
        }

        private RelayCommand _editRole;
        public RelayCommand EditRole
        {
            get
            {
                return _editRole ??
                    (_editRole = new RelayCommand(obj =>
                    {
                        WindowNewRole wnRole = new WindowNewRole
                        {
                            Title = "Редактирование должности",
                        };

                        Role role = SelectedRole;
                        Role tempRole = role.ShallowCopy();
                        wnRole.DataContext = tempRole;

                        if (wnRole.ShowDialog() == true)
                        {
                            role.NameRole = tempRole.NameRole;
                            SaveChanges(ListRole);
                        }
                    }, (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        private RelayCommand _deleteRole;
        public RelayCommand DeleteRole
        {
            get
            {
                return _deleteRole ??
                    (_deleteRole = new RelayCommand(obj =>
                    {
                        Role role = SelectedRole;
                        MessageBoxResult result = MessageBox.Show(
                            $"Удалить данные по должности: {role.NameRole}",
                            "Предупреждение",
                            MessageBoxButton.OKCancel,
                            MessageBoxImage.Warning);

                        if (result == MessageBoxResult.OK)
                        {
                            ListRole.Remove(role);
                            SaveChanges(ListRole);
                        }
                    }, (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        #endregion

        #region JSON методы

        public ObservableCollection<Role> LoadRole()
        {
            try
            {
                _jsonRoles = File.ReadAllText(path);
                if (_jsonRoles != null)
                {
                    ListRole = JsonConvert.DeserializeObject<ObservableCollection<Role>>(_jsonRoles);
                    return ListRole;
                }
                else
                {
                    return new ObservableCollection<Role>();
                }
            }
            catch (Exception ex)
            {
                Error = "Ошибка загрузки json файла\n" + ex.Message;
                return new ObservableCollection<Role>();
            }
        }

        private void SaveChanges(ObservableCollection<Role> listRole)
        {
            try
            {
                var jsonRole = JsonConvert.SerializeObject(listRole, Formatting.Indented);
                using (StreamWriter writer = File.CreateText(path))
                {
                    writer.Write(jsonRole);
                }
            }
            catch (IOException e)
            {
                Error = "Ошибка записи json файла\n" + e.Message;
                MessageBox.Show(Error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}