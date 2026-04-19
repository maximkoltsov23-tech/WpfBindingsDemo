using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace WpfBindingsDemo.ViewModels
{
    public class TwoWayBindingViewModel : INotifyPropertyChanged
    {
        private string _userText = "Привет!";
        private double _sliderValue = 50;

        public string UserText
        {
            get => _userText;
            set
            {
                _userText = value;
                OnPropertyChanged();
            }
        }

        public double SliderValue
        {
            get => _sliderValue;
            set
            {
                _sliderValue = value;
                OnPropertyChanged();
            }
        }

        public ICommand ResetCommand { get; }

        public TwoWayBindingViewModel()
        {
            ResetCommand = new RelayCommand(Reset);
        }

        private void Reset()
        {
            UserText = "Сброшено!";
            SliderValue = 50;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}