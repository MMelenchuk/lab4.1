using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace lab4._1.Model
{
    public class Role : INotifyPropertyChanged
    {
        private string _nameRole;

        public int Id { get; set; }

        public string NameRole
        {
            get { return _nameRole; }
            set
            {
                _nameRole = value;
                OnPropertyChanged("NameRole");
            }
        }

        public Role() { }

        public Role(int id, string nameRole)
        {
            this.Id = id;
            this.NameRole = nameRole;
        }

        public Role ShallowCopy()
        {
            return (Role)this.MemberwiseClone();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}