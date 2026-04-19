using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfBindingsDemo.ViewModels
{
    public partial class OneWayBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private double _usdRate = 96.5;

        [ObservableProperty]
        private double _rateMultiplier = 1.0;

        public double ModifiedRate => UsdRate * RateMultiplier;

        partial void OnRateMultiplierChanged(double value)
        {
            OnPropertyChanged(nameof(ModifiedRate));
        }

        partial void OnUsdRateChanged(double value)
        {
            OnPropertyChanged(nameof(ModifiedRate));
        }
    }
}