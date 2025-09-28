using ReactiveUI;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace WeatherForecastApp.ViewModels
{
    public class MainWindowViewModel : ViewModelBase, INotifyPropertyChanged
    {


        public MainWindowViewModel()
        {
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}