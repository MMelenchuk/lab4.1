using lab4._1.ViewModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace lab4._1.Model
{
    public class Person : INotifyPropertyChanged
    {
        private int _id;
        private int _roleId;
        private string _firstName;
        private string _lastName;
        private DateTime _birthday; 

        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged("Id");
            }
        }

        public int RoleId
        {
            get { return _roleId; }
            set
            {
                _roleId = value;
                OnPropertyChanged("RoleId");
            }
        }

        public string FirstName
        {
            get { return _firstName; }
            set
            {
                _firstName = value;
                OnPropertyChanged("FirstName");
            }
        }

        public string LastName
        {
            get { return _lastName; }
            set
            {
                _lastName = value;
                OnPropertyChanged("LastName");
            }
        }

        public DateTime Birthday 
        {
            get { return _birthday; }
            set
            {
                _birthday = value;
                OnPropertyChanged("Birthday");
            }
        }

        public Person() { }

        public Person(int id, int roleId, string firstName, string lastName, DateTime birthday)
        {
            Id = id;
            RoleId = roleId;
            FirstName = firstName;
            LastName = lastName;
            Birthday = birthday;
        }

        public Person CopyFromPersonDPO(PersonDPO perDpo)
        {
            RoleViewModel vmRole = new RoleViewModel();
            int roleId = 0;

            foreach (var r in vmRole.ListRole)
            {
                if (r.NameRole == perDpo.RoleName)
                {
                    roleId = r.Id;
                    break;
                }
            }

            return new Person
            {
                Id = perDpo.Id,
                RoleId = roleId,
                FirstName = perDpo.FirstName,
                LastName = perDpo.LastName,
                Birthday = perDpo.Birthday 
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}