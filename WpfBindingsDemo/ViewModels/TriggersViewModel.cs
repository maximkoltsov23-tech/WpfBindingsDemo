using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsDemo.ViewModels
{
    public partial class TriggersViewModel : ObservableObject
    {
        [RelayCommand]
        private void ResetTriggers()
        {
            System.Diagnostics.Debug.WriteLine("Триггеры сброшены");
        }
    }
}