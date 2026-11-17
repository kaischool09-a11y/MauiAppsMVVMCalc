using System.Windows.Input;

namespace ViewModels
{
    public class WelcomeViewModel
    {
        public ICommand NavigateToMathCalcCommand { get; }
        public ICommand NavigateToCalcAgeCommand { get; }
        public ICommand NavigateToTemperatureCommand { get; }

        public ICommand NavigateToCurrencyCommand { get; }
        public WelcomeViewModel()
        {

            NavigateToMathCalcCommand = new Command(async () => await Shell.Current.GoToAsync("///CalculatorPage"));

            NavigateToCalcAgeCommand = new Command(async () => await Shell.Current.GoToAsync("//CalcAge"));

            NavigateToTemperatureCommand = new Command(async () => await Shell.Current.GoToAsync("//TemperaturePage"));

            NavigateToCurrencyCommand = new Command(async () => await Shell.Current.GoToAsync("//CurrencyExchangePage"));
        }
    }
}
