using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ViewModels
{

    public class CurrencyExchangeViewModel : BaseViewModel, INotifyPropertyChanged
    {
        private string _amount = "";
        private string _result = "";
        private string _fromCurrency = "ILS";
        private string _toCurrency = "USD";

        // List of currencies
        public List<string> Currencies { get; set; } =
            new List<string>
            {
            "ILS",
            "USD",
            "EUR",
            "GBP"
            };

        // Exchange rates (example rates)
        private Dictionary<string, double> Rates =
            new Dictionary<string, double>
            {
            { "ILS", 1.0 },
            { "USD", 3.65 },
            { "EUR", 3.95 },
            { "GBP", 4.60 }
            };

        public string Amount
        {
            get => _amount;
            set
            {
                _amount = value;
                OnPropertyChanged();
            }
        }

        public string Result
        {
            get => _result;
            set
            {
                _result = value;
                OnPropertyChanged();
            }
        }

        public string FromCurrency
        {
            get => _fromCurrency;
            set
            {
                _fromCurrency = value;
                OnPropertyChanged();
            }
        }

        public string ToCurrency
        {
            get => _toCurrency;
            set
            {
                _toCurrency = value;
                OnPropertyChanged();
            }
        }

        public ICommand ConvertCommand { get; }
        
        public CurrencyExchangeViewModel()
        {
            ConvertCommand = new Command(ConvertCurrency);

         
        }

        private void ConvertCurrency()
        {
            if (!double.TryParse(Amount, out double amount) || amount < 0)
            {
                Result = "Please enter a valid amount";
                return;
            }

            // Convert the amount to ILS first
            double amountInILS = amount * Rates[FromCurrency];

            // Convert from ILS to the selected currency
            double convertedAmount = amountInILS / Rates[ToCurrency];

            Result = $"{convertedAmount:F2} {ToCurrency}";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
