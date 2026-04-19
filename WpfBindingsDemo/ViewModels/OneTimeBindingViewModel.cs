using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace WpfBindingsDemo.ViewModels
{
    public class OneTimeBindingViewModel : INotifyPropertyChanged
    {
        private string _loadTime;

        public string LoadTime
        {
            get => _loadTime;
            set
            {
                _loadTime = value;
                OnPropertyChanged();
            }
        }

        public ICommand RefreshCommand { get; }

        public OneTimeBindingViewModel()
        {
            _loadTime = DateTime.Now.ToString("HH:mm:ss.fff");
            RefreshCommand = new RelayCommand(RefreshTime);
        }

        private void RefreshTime()
        {
            LoadTime = DateTime.Now.ToString("HH:mm:ss.fff");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}