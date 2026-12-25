using Microsoft.AspNetCore.SignalR;

namespace PlayVerse.Infrastructure.Realtime;

public class LobbyHub : Hub
{
    public async Task AnnounceAudience(string audienceMode)
    {
        await Clients.All.SendAsync("LobbyPulse", new
        {
            audienceMode,
            timestamp = DateTime.UtcNow
        });
    }
}
