namespace IvyTest.Apps;

[App(icon: Icons.Send, title: "Message Sender")]
public class SenderApp : ViewBase
{
    public override object? Build()
    {
        var signal = Context.CreateSignal<MessageSignal, string, string>();
        var message = UseState("");
        var lastResponse = UseState("");

        async ValueTask OnSend(Event<Button> _)
        {
            Console.WriteLine($"Sending signal");

            if (!string.IsNullOrWhiteSpace(message.Value))
            {
                var results = await signal.Send(message.Value);
                Console.WriteLine($"Signal sent, got {results.Length} responses");
                lastResponse.Set(string.Join(", ", results));
                message.Set("");
            }
        }

        return Layout.Vertical()
            | Text.H2("Message Sender")
            | new Card(
                Layout.Vertical()
                | message.ToTextInput().Placeholder("Type your message...")
                | new Button("Send Message", OnSend)
            ).Title("Send Message")
            | (string.IsNullOrEmpty(lastResponse.Value)
                ? null
                : new Card(Text.P(lastResponse.Value)).Title("Response")
            );
    }
}