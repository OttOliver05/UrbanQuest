using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using UrbanQuest.Models;
using UrbanQuest.ViewModels;

namespace UrbanQuest.Views;

public partial class MapPage : ContentPage
{
    private readonly MapViewModel _vm;
    private bool _centered;

    public MapPage(MapViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();

        if (!_centered)
        {
            var center = _vm.UserLocation ?? new Location(47.4979, 19.0402); // Budapest belváros
            map.MoveToRegion(MapSpan.FromCenterAndRadius(center, Distance.FromKilometers(3)));
            _centered = true;
        }
    }

    private void OnPinMarkerClicked(object? sender, PinClickedEventArgs e)
    {
        var pin = sender as Pin;
        if (pin != null && pin.BindingContext is Place place)
            _vm.SelectedPlace = place;
        e.HideInfoWindow = false;
    }
}