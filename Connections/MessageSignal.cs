namespace IvyTest.Connections;

public class Message
{
    public string Text { get; set; }
}

[Signal(BroadcastType.Server)]
public class MessageSignal : AbstractSignal<Message, string> { }

