using CommunityToolkit.Mvvm.Messaging.Messages;

namespace UrbanQuest.Messages;

public class QrScannedMessage : ValueChangedMessage<string>
{

    public QrScannedMessage(string value) : base(value) { }
}