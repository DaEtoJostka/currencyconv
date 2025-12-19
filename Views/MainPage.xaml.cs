using currencyconv.ViewModels;

namespace currencyconv.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        
        // Handle DatePicker unfocus to hide it again
        HiddenDatePicker.Unfocused += (s, e) => HiddenDatePicker.IsVisible = false;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }
    
    private void OnDateIconClicked(object sender, EventArgs e)
    {
        // Show the DatePicker and give it focus to open the picker dialog
        HiddenDatePicker.IsVisible = true;
        HiddenDatePicker.Focus();
    }
}
