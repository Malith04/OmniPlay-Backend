using Microsoft.AspNetCore.SignalR;
using PlayVerse.Application.Interfaces;

namespace PlayVerse.Infrastructure.Realtime;

public class GameHub(IGameRoomManager roomManager) : Hub
{
    public async Task JoinRoom(string roomCode, string playerId, string displayName, string avatarEmoji)
    {
        var (success, error, room) = roomManager.JoinRoom(roomCode, Context.ConnectionId, playerId, displayName, avatarEmoji);
        if (!success || room is null)
        {
            await Clients.Caller.SendAsync("RoomError", error ?? "Unable to join room.");
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, room.RoomCode);
        await Clients.Group(room.RoomCode).SendAsync("RoomUpdated", room);
    }

    public async Task MakeMove(string roomCode, string playerId, int index)
    {
        var (success, error, room) = roomManager.ApplyMove(roomCode, playerId, index);
        if (!success || room is null)
        {
            await Clients.Caller.SendAsync("RoomError", error ?? "Invalid move.");
            return;
        }

        await Clients.Group(room.RoomCode).SendAsync("RoomUpdated", room);
    }

    public async Task RestartGame(string roomCode)
    {
        var (success, error, room) = roomManager.RestartRoom(roomCode);
        if (!success || room is null)
        {
            await Clients.Caller.SendAsync("RoomError", error ?? "Could not restart game.");
            return;
        }

        await Clients.Group(room.RoomCode).SendAsync("RoomUpdated", room);
    }

    public async Task SendChat(string roomCode, string senderName, string avatarEmoji, string text)
    {
        var (success, error, message, room) = roomManager.AddChatMessage(roomCode, senderName, avatarEmoji, text);
        if (!success || message is null || room is null)
        {
            await Clients.Caller.SendAsync("RoomError", error ?? "Message rejected.");
            return;
        }

        await Clients.Group(room.RoomCode).SendAsync("ChatReceived", message);
        await Clients.Group(room.RoomCode).SendAsync("RoomUpdated", room);
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        roomManager.RemoveConnection(Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }
}
