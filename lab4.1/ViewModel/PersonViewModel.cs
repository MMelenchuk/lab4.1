using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using lab4._1.Helper;
using lab4._1.Model;
using lab4._1.View;

namespace lab4._1.ViewModel
{
    public class PersonViewModel : INotifyPropertyChanged
    {
        readonly string path = @"..\..\DataModels\PersonData.json"; public string Error { get; set; }

        private PersonDPO _selectedPersonDpo;
        public PersonDPO SelectedPersonDpo
        {
            get { return _selectedPersonDpo; }
            set
            {
                _selectedPersonDpo = value;
                OnPropertyChanged("SelectedPersonDpo");
            }
        }

        public ObservableCollection<Person> ListPerson { get; set; }
        public ObservableCollection<PersonDPO> ListPersonDpo { get; set; }
        public ObservableCollection<Role> Roles { get; set; }

        public PersonViewModel(ObservableCollection<Role> roles)
        {
            Roles = roles;
            ListPerson = new ObservableCollection<Person>();
            ListPersonDpo = new ObservableCollection<PersonDPO>();

            ListPerson = LoadPerson();
            ListPersonDpo = GetListPersonDpo();
        }

        public ObservableCollection<PersonDPO> GetListPersonDpo()
        {
            ObservableCollection<PersonDPO> tempList = new ObservableCollection<PersonDPO>();
            foreach (var person in ListPerson)
            {
                PersonDPO p = new PersonDPO().CopyFromPerson(person);
                p.SelectedRole = Roles.FirstOrDefault(r => r.Id == person.RoleId);
                tempList.Add(p);
            }
            return tempList;
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var p in ListPerson)
            {
                if (p.Id > max) max = p.Id;
            }
            return max;
        }

        #region Команды для сотрудников

        private RelayCommand _addPerson;
        public RelayCommand AddPerson
        {
            get
            {
                if (_addPerson == null)
                {
                    _addPerson = new RelayCommand(obj =>
                    {
                        WindowNewEmployee wnPerson = new WindowNewEmployee
                        {
                            Title = "Новый сотрудник"
                        };

                        int maxIdPerson = MaxId() + 1;
                        PersonDPO per = new PersonDPO
                        {
                            Id = maxIdPerson,
                            Birthday = DateTime.Now,                           
                            SelectedRole = Roles.FirstOrDefault()
                        };

                        per.Roles = Roles;
                        wnPerson.DataContext = per;

                        if (wnPerson.ShowDialog() == true)
                        {
                            per.RoleName = per.SelectedRole != null ? per.SelectedRole.NameRole : null;
                            ListPersonDpo.Add(per);

                            Person p = new Person().CopyFromPersonDPO(per);
                            ListPerson.Add(p);


                            SaveChanges(ListPerson);
                        }
                    });
                }
                return _addPerson;
            }
        }

        private RelayCommand _editPerson;
        public RelayCommand EditPerson
        {
            get
            {
                if (_editPerson == null)
                {
                    _editPerson = new RelayCommand(obj =>
                    {
                        if (SelectedPersonDpo == null) return;

                        WindowNewEmployee wnPerson = new WindowNewEmployee
                        {
                            Title = "Редактирование сотрудника"
                        };

                        PersonDPO tempPerson = SelectedPersonDpo.ShallowCopy();
                        tempPerson.SelectedRole = Roles.FirstOrDefault(r => r.NameRole == tempPerson.RoleName);
                        tempPerson.Roles = Roles;
                        wnPerson.DataContext = tempPerson;

                        if (wnPerson.ShowDialog() == true)
                        {
                            SelectedPersonDpo.FirstName = tempPerson.FirstName;
                            SelectedPersonDpo.LastName = tempPerson.LastName;
                            SelectedPersonDpo.Birthday = tempPerson.Birthday;                        
                            SelectedPersonDpo.RoleName = tempPerson.SelectedRole != null ? tempPerson.SelectedRole.NameRole : null;

                            var person = ListPerson.FirstOrDefault(p => p.Id == SelectedPersonDpo.Id);
                            if (person != null)
                            {
                                person.FirstName = tempPerson.FirstName;
                                person.LastName = tempPerson.LastName;
                                person.Birthday = tempPerson.Birthday; 
                            } 
                            SaveChanges(ListPerson);
                        }
                    }, obj => SelectedPersonDpo != null);
                }
                return _editPerson;
            }
        }

        private RelayCommand _deletePerson;
        public RelayCommand DeletePerson
        {
            get
            {
                if (_deletePerson == null)
                {
                    _deletePerson = new RelayCommand(obj =>
                    {
                        if (SelectedPersonDpo == null) return;

                        MessageBoxResult result = MessageBox.Show(
                            $"Удалить данные по сотруднику:\n{SelectedPersonDpo.LastName} {SelectedPersonDpo.FirstName}",
                            "Предупреждение",
                            MessageBoxButton.OKCancel,
                            MessageBoxImage.Warning);

                        if (result == MessageBoxResult.OK)
                        {
                            var personToRemove = SelectedPersonDpo;
                            ListPersonDpo.Remove(personToRemove);

                            var person = ListPerson.FirstOrDefault(p => p.Id == personToRemove.Id);
                            if (person != null)
                                ListPerson.Remove(person);

                            SelectedPersonDpo = null;
                            SaveChanges(ListPerson);
                        }
                    }, obj => SelectedPersonDpo != null);
                }
                return _deletePerson;
            }
        }

        #endregion

        #region JSON методы

        public ObservableCollection<Person> LoadPerson()
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new ObservableCollection<Person>();
                }

                string jsonContent = File.ReadAllText(path); // Используем локальную переменную
                if (!string.IsNullOrEmpty(jsonContent))
                {
                    ListPerson = JsonConvert.DeserializeObject<ObservableCollection<Person>>(jsonContent);
                    return ListPerson;
                }
                else
                {
                    return new ObservableCollection<Person>();
                }
            }
            catch (Exception ex)
            {
                Error = "Ошибка загрузки json файла\n" + ex.Message;
                return new ObservableCollection<Person>();
            }
        }

        private void SaveChanges(ObservableCollection<Person> listPersons)
        {
            try
            {
                var jsonPerson = JsonConvert.SerializeObject(listPersons, Formatting.Indented);

                string directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(path, jsonPerson);
            }
            catch (Exception ex)
            {
                Error = "Ошибка записи json файла\n" + ex.Message;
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