using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsDemo.ViewModels
{
    public partial class DefaultBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _userText = "";

        [RelayCommand]
        private void Clear()
        {
            UserText = "";
        }
    }
}