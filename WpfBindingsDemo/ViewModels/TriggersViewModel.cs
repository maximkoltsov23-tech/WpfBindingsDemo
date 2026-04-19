using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace WpfBindingsDemo.ViewModels
{
    public class TriggersViewModel : INotifyPropertyChanged
    {
        public ICommand ResetTriggersCommand { get; }

        public TriggersViewModel()
        {
            ResetTriggersCommand = new RelayCommand(ResetTriggers);
        }

        private void ResetTriggers()
        {
            System.Diagnostics.Debug.WriteLine("Триггеры сброшены");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}