using ViewModels;
namespace Views;
public partial class CurrencyExchangePage : ContentPage
{
    public CurrencyExchangePage() : this(new CurrencyExchangeViewModel())
    {
    }

    public CurrencyExchangePage(CurrencyExchangeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
