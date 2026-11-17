using UrbanQuest.Views;

namespace UrbanQuest;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute("stampdetail", typeof(StampDetailPage));
        Routing.RegisterRoute("qrscan", typeof(QrScanPage));
    }
}