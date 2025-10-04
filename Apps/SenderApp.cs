namespace IvyTest.Apps;

[App(icon: Icons.Send, title: "Message Sender")]
public class SenderApp : ViewBase
{
    public override object? Build()
    {
        var signal = Context.CreateSignal<MessageSignal, Message, string>();
        var messageText = UseState("");
        var lastResponse = UseState("");

        async ValueTask OnSend(Event<Button> _)
        {
            Console.WriteLine($"Sending signal");

            if (!string.IsNullOrWhiteSpace(messageText.Value))
            {
                var message = new Message { Text = messageText.Value };
                var results = await signal.Send(message);
                Console.WriteLine($"Message sent {message.Text}, got {results.Length} responses");
                lastResponse.Set(string.Join(", ", results));
                messageText.Set("");
            }
        }

        return Layout.Vertical()
            | Text.H2("Message Sender")
            | new Card(
                Layout.Vertical()
                | messageText.ToTextInput().Placeholder("Type your message...")
                | new Button("Send Message", OnSend)
            ).Title("Send Message")
            | (string.IsNullOrEmpty(lastResponse.Value)
                ? null
                : new Card(Text.P(lastResponse.Value)).Title("Response")
            );
    }
}