using PlayVerse.Application.DTOs;
using PlayVerse.Domain.Entities;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(string value);
    bool Verify(string value, string storedHash);
}

public interface ITokenService
{
    string GenerateToken(User user);
}

public interface IPlayVerseStore
{
    User? GetUserByEmail(string email);
    User? GetUserById(Guid id);
    IReadOnlyList<User> GetAllUsers();
    User CreateUser(User user);
    void UpdateUser(User user);

    IReadOnlyList<Game> GetGames(AudienceMode? audience = null);
    Game? GetGameBySlug(string slug);

    MatchRecord AddMatchRecord(MatchRecord record, LeaderboardEntry leaderboardEntry);
    IReadOnlyList<MatchRecord> GetMatchesByUser(Guid userId, int limit = 50);
    IReadOnlyList<LeaderboardEntry> GetLeaderboard(string gameSlug, Timeframe timeframe, Difficulty? difficulty, int limit = 50);
    IReadOnlyList<GlobalRankRowDto> GetGlobalRankings(int limit = 50);
    int GetGlobalRank(Guid userId);
}

public interface IGameRoomManager
{
    RoomStateDto CreateRoom(string gameSlug, Difficulty difficulty, AudienceMode audienceMode, int teamSize, string playerId, string displayName, string avatarEmoji);
    RoomStateDto? GetRoom(string roomCode);
    (bool Success, string? Error, RoomStateDto? Room) JoinRoom(string roomCode, string connectionId, string playerId, string displayName, string avatarEmoji);
    (bool Success, string? Error, RoomStateDto? Room) ApplyMove(string roomCode, string playerId, int index);
    (bool Success, string? Error, RoomStateDto? Room) RestartRoom(string roomCode);
    (bool Success, string? Error, ChatMessageDto? Message, RoomStateDto? Room) AddChatMessage(string roomCode, string senderName, string avatarEmoji, string text);
    void RegisterConnection(string roomCode, string connectionId, string playerId);
    string? RemoveConnection(string connectionId);
}
