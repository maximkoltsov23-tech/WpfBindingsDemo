using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsDemo.ViewModels
{
    public partial class OneTimeBindingViewModel : ObservableObject
    {
        public string LoadTime => DateTime.Now.ToString("HH:mm:ss.fff");

        [RelayCommand]
        private void Refresh()
        {
            OnPropertyChanged(nameof(LoadTime));
        }
    }
}