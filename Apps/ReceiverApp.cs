namespace IvyTest.Apps;

[App(icon: Icons.Inbox, title: "Message Receiver")]
public class ReceiverApp : ViewBase
{
    public override object? Build()
    {
        var signal = Context.UseSignal<MessageSignal, Message, string>();
        var lastMessage = UseState("");

        UseEffect(() => signal.Receive(message =>
        {
            Console.WriteLine($"Received a signal: {message.Text}");

            lastMessage.Set(message.Text);
            return $"Received: {message.Text}";
        }));

        return Layout.Vertical(
            Text.H2("Message Receiver"),
            new Card(
                string.IsNullOrEmpty(lastMessage.Value)
                    ? Text.Muted("No messages received yet...")
                    : Text.P(lastMessage.Value)
            ).Title("Last Received Message")
        );
    }
}
