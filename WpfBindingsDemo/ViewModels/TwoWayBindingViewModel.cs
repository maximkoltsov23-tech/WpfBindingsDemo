using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsDemo.ViewModels
{
    public partial class TwoWayBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _userText = "Привет!";

        [ObservableProperty]
        private double _sliderValue = 50;

        [RelayCommand]
        private void Reset()
        {
            UserText = "Сброшено!";
            SliderValue = 50;
        }
    }
}