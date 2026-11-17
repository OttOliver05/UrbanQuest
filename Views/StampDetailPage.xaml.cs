using UrbanQuest.ViewModels;

namespace UrbanQuest.Views;

public partial class StampDetailPage : ContentPage
{
    public StampDetailPage(StampDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}