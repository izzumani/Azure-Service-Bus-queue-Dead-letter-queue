using Azure.Messaging.ServiceBus;

// First try one message
await ReceiveMessages(1);

async Task ReceiveMessages(int numberOfMessages)
{
    // We need a new connection string for listening purposes
    string queueName="appqueue/$DeadLetterQueue";
    string connectionString="<Endpoint=sb://namespace.servicebus.windows.net/;SharedAccessKeyName=SharedAccessKeyName;SharedAccessKey=SharedAccessKey;EntityPath=queuename/$DeadLetterQueue>";
    ServiceBusClient serviceBusClient = new ServiceBusClient(connectionString);
    ServiceBusReceiver receiver=serviceBusClient.CreateReceiver(queueName,
    new ServiceBusReceiverOptions() {ReceiveMode=ServiceBusReceiveMode.PeekLock});

    IReadOnlyList<ServiceBusReceivedMessage> receivedMessages=await receiver.ReceiveMessagesAsync(maxMessages: numberOfMessages);

    foreach (ServiceBusReceivedMessage message in receivedMessages)
    {
        Console.WriteLine($"Message Id : {message.MessageId}");
        Console.WriteLine($"Message Body : {message.Body}");
        await receiver.CompleteMessageAsync(message);
    }
}
