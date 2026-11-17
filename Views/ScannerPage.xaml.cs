using UrbanQuest.ViewModels;

namespace UrbanQuest.Views;

public partial class ScannerPage : ContentPage
{
    public ScannerPage(ScannerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}