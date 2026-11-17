using UrbanQuest.ViewModels;

namespace UrbanQuest.Views;

public partial class CollectionPage : ContentPage
{
    private readonly CollectionViewModel _vm;

    public CollectionPage(CollectionViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}