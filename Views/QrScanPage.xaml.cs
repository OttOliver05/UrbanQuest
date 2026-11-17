using CommunityToolkit.Mvvm.Messaging;
using UrbanQuest.Messages;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace UrbanQuest.Views;

public partial class QrScanPage : ContentPage
{
    private bool _handled;

    public QrScanPage()
    {
        InitializeComponent();

        cameraView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormat.QrCode, 
            AutoRotate = true,              
            Multiple = false                
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var status = await Permissions.RequestAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            await DisplayAlert("Kamera", "A QR-olvasáshoz engedélyezd a kamerát.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        _handled = false;
        cameraView.IsDetecting = true;   
    }

    protected override void OnDisappearing()
    {
        cameraView.IsDetecting = false;  
        base.OnDisappearing();
    }

    
    private void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        var value = e.Results?.FirstOrDefault()?.Value;
        if (_handled || string.IsNullOrWhiteSpace(value)) return;
        _handled = true; 

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            cameraView.IsDetecting = false;
            await Shell.Current.GoToAsync("..");                              
            WeakReferenceMessenger.Default.Send(new QrScannedMessage(value)); 
        });
    }

    private void OnTorchClicked(object? sender, EventArgs e)
        => cameraView.IsTorchOn = !cameraView.IsTorchOn;

    private async void OnCancelClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");
}