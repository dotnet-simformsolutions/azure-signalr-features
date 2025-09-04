namespace QuickChat.Hubs;

public class ChatHub(ILogger<ChatHub> logger) : Hub
{
    private static readonly Dictionary<string, string> _userConnections = new();
    private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(50);

    public override Task OnConnectedAsync()
    {
        logger.LogInformation($"Hub - User with ConnectionId {Context.ConnectionId} connected.", Context.ConnectionId);

        return base.OnConnectedAsync();
    }

    public Task RegisterUser(string username)
    {
        _userConnections[username] = Context.ConnectionId;

        return Task.CompletedTask;
    }

    public async Task SendPrivateMessage(string sender, string receiver, string message)
    {
        await _semaphore.WaitAsync();

        try
        {
            if (_userConnections.TryGetValue(receiver, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceivePrivateMessage", sender, message);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task BroadcastMessage(string message)
    {
        await Clients.All.SendAsync("ReceiveBroadcast", message);
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        var user = _userConnections.FirstOrDefault(x => x.Value == Context.ConnectionId).Key;
        if (user != null)
        {
            _userConnections.Remove(user);
        }

        logger.LogInformation($"Hub - User with ConnectionId {Context.ConnectionId} disconnected.", Context.ConnectionId);

        return base.OnDisconnectedAsync(exception);
    }
}
