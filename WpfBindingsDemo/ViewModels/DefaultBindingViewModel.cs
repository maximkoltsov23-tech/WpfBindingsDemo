using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace WpfBindingsDemo.ViewModels
{
    public class DefaultBindingViewModel : INotifyPropertyChanged
    {
        private string _userText = "";

        public string UserText
        {
            get => _userText;
            set
            {
                _userText = value;
                OnPropertyChanged();
            }
        }

        public ICommand ClearCommand { get; }

        public DefaultBindingViewModel()
        {
            ClearCommand = new RelayCommand(ClearText);
        }

        private void ClearText()
        {
            UserText = "";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}