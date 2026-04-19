using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfBindingsDemo.ViewModels
{
    public class OneWayBindingViewModel : INotifyPropertyChanged
    {
        private double _usdRate = 96.5;
        private double _rateMultiplier = 1.0;

        public double UsdRate
        {
            get => _usdRate;
            set
            {
                _usdRate = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ModifiedRate));
            }
        }

        public double RateMultiplier
        {
            get => _rateMultiplier;
            set
            {
                _rateMultiplier = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ModifiedRate));
            }
        }

        public double ModifiedRate => UsdRate * RateMultiplier;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}