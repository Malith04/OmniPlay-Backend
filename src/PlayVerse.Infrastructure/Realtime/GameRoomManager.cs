using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using PlayVerse.Application.DTOs;
using PlayVerse.Application.Interfaces;
using PlayVerse.Application.Services;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Infrastructure.Realtime;

public class GameRoomManager : IGameRoomManager
{
    private const string CodeChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    private sealed class RoomState
    {
        public required string RoomCode { get; init; }
        public required string GameSlug { get; init; }
        public required Difficulty Difficulty { get; init; }
        public required AudienceMode AudienceMode { get; init; }
        public required int TeamSize { get; init; }
        public bool ChatEnabled => true;
        public string Status { get; set; } = "Waiting";
        public required string[] Board { get; set; }
        public required int Rows { get; init; }
        public required int Cols { get; init; }
        public int CurrentTurnSlot { get; set; }
        public string? WinnerSymbol { get; set; }
        public bool IsDraw { get; set; }
        public int[]? WinningLine { get; set; }
        public List<ParticipantDto> Participants { get; } = [];
        public List<ChatMessageDto> Messages { get; } = [];
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    private readonly ConcurrentDictionary<string, RoomState> _rooms = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, string> _connectionToRoom = new();

    public RoomStateDto CreateRoom(string gameSlug, Difficulty difficulty, AudienceMode audienceMode, int teamSize, string playerId, string displayName, string avatarEmoji)
    {
        var code = GenerateRoomCode();
        var isConnectFour = gameSlug.Equals("connect-four", StringComparison.OrdinalIgnoreCase);
        var rows = isConnectFour ? 6 : 3;
        var cols = isConnectFour ? 7 : 3;
        var clampedTeamSize = Math.Clamp(teamSize, 1, 10);

        var room = new RoomState
        {
            RoomCode = code,
            GameSlug = gameSlug,
            Difficulty = difficulty,
            AudienceMode = audienceMode,
            TeamSize = clampedTeamSize,
            Rows = rows,
            Cols = cols,
            Board = new string[rows * cols]
        };
        Array.Fill(room.Board, "");

        room.Participants.Add(new ParticipantDto(
            playerId,
            SanitizeName(displayName),
            string.IsNullOrWhiteSpace(avatarEmoji) ? "🎮" : avatarEmoji,
            0,
            0,
            false
        ));

        _rooms[code] = room;
        return ToDto(room);
    }

    public RoomStateDto? GetRoom(string roomCode)
    {
        if (string.IsNullOrWhiteSpace(roomCode)) return null;
        var normalized = NormalizeCode(roomCode);
        return _rooms.TryGetValue(normalized, out var room) ? ToDto(room) : null;
    }

    public (bool Success, string? Error, RoomStateDto? Room) JoinRoom(string roomCode, string connectionId, string playerId, string displayName, string avatarEmoji)
    {
        var normalized = NormalizeCode(roomCode);
        if (!_rooms.TryGetValue(normalized, out var room))
        {
            return (false, "Room not found. Double-check the 6-character code.", null);
        }

        lock (room)
        {
            var existing = room.Participants.FirstOrDefault(p => p.PlayerId == playerId);
            if (existing is null)
            {
                var maxPlayers = Math.Max(2, room.TeamSize * 2);
                if (room.Participants.Count >= maxPlayers)
                {
                    return (false, $"This {room.TeamSize}v{room.TeamSize} room is already full ({room.Participants.Count}/{maxPlayers} players).", ToDto(room));
                }

                room.Participants.Add(new ParticipantDto(
                    playerId,
                    SanitizeName(displayName),
                    string.IsNullOrWhiteSpace(avatarEmoji) ? "✨" : avatarEmoji,
                    room.Participants.Count,
                    0,
                    false
                ));
            }

            if (room.Participants.Count == 2 && room.Status == "Waiting")
            {
                room.Status = "Active";
            }

            room.UpdatedAt = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(connectionId))
            {
                _connectionToRoom[connectionId] = normalized;
            }
            return (true, null, ToDto(room));
        }
    }

    public (bool Success, string? Error, RoomStateDto? Room) ApplyMove(string roomCode, string playerId, int index)
    {
        var normalized = NormalizeCode(roomCode);
        if (!_rooms.TryGetValue(normalized, out var room))
        {
            return (false, "Room not found.", null);
        }

        lock (room)
        {
            if (room.Status == "Completed")
            {
                return (false, "Round finished — press Rematch to play again!", ToDto(room));
            }

            if (room.Participants.Count < 2)
            {
                return (false, "Waiting for a second player to join.", ToDto(room));
            }

            var player = room.Participants.FirstOrDefault(p => p.PlayerId == playerId);
            if (player is null)
            {
                return (false, "You are not a participant in this room.", ToDto(room));
            }

            if (player.Slot != room.CurrentTurnSlot)
            {
                return (false, "It's your opponent's turn.", ToDto(room));
            }

            var symbol = player.Slot == 0 ? "X" : "O";
            string? winner = null;
            int[]? winningLine = null;
            bool isDraw = false;

            if (room.GameSlug.Equals("connect-four", StringComparison.OrdinalIgnoreCase))
            {
                var (targetIdx, ok) = BoardGameEngine.DropConnectFourDisc(room.Board, index, symbol, room.Rows, room.Cols);
                if (!ok || targetIdx < 0)
                {
                    return (false, "That column is full or invalid.", ToDto(room));
                }
                (winner, winningLine, isDraw) = BoardGameEngine.EvaluateConnectFour(room.Board, room.Rows, room.Cols);
            }
            else
            {
                if (index < 0 || index >= room.Board.Length || !string.IsNullOrEmpty(room.Board[index]))
                {
                    return (false, "That square is already occupied.", ToDto(room));
                }
                room.Board[index] = symbol;
                (winner, winningLine, isDraw) = BoardGameEngine.EvaluateTicTacToe(room.Board);
            }

            if (winner is not null || isDraw)
            {
                room.Status = "Completed";
                room.WinnerSymbol = winner;
                room.WinningLine = winningLine;
                room.IsDraw = isDraw;

                if (winner is not null)
                {
                    var winSlot = winner == "X" ? 0 : 1;
                    var pIdx = room.Participants.FindIndex(p => p.Slot == winSlot);
                    if (pIdx >= 0)
                    {
                        var p = room.Participants[pIdx];
                        room.Participants[pIdx] = p with { Score = p.Score + 1 };
                    }
                }
            }
            else
            {
                room.CurrentTurnSlot = room.CurrentTurnSlot == 0 ? 1 : 0;
            }

            room.UpdatedAt = DateTime.UtcNow;
            return (true, null, ToDto(room));
        }
    }

    public (bool Success, string? Error, RoomStateDto? Room) RestartRoom(string roomCode)
    {
        var normalized = NormalizeCode(roomCode);
        if (!_rooms.TryGetValue(normalized, out var room))
        {
            return (false, "Room not found.", null);
        }

        lock (room)
        {
            Array.Fill(room.Board, "");
            room.Status = room.Participants.Count >= 2 ? "Active" : "Waiting";
            room.CurrentTurnSlot = 0;
            room.WinnerSymbol = null;
            room.WinningLine = null;
            room.IsDraw = false;
            room.UpdatedAt = DateTime.UtcNow;
            return (true, null, ToDto(room));
        }
    }

    public (bool Success, string? Error, ChatMessageDto? Message, RoomStateDto? Room) AddChatMessage(string roomCode, string senderName, string avatarEmoji, string text)
    {
        var normalized = NormalizeCode(roomCode);
        if (!_rooms.TryGetValue(normalized, out var room))
        {
            return (false, "Room not found.", null, null);
        }

        lock (room)
        {
            if (!room.ChatEnabled)
            {
                return (false, "Public chat is disabled in Kids Mode for child safety.", null, ToDto(room));
            }

            var clean = SanitizeChat(text);
            if (string.IsNullOrWhiteSpace(clean))
            {
                return (false, "Message cannot be empty.", null, ToDto(room));
            }

            var msg = new ChatMessageDto(
                Guid.NewGuid().ToString("N")[..8],
                SanitizeName(senderName),
                string.IsNullOrWhiteSpace(avatarEmoji) ? "💬" : avatarEmoji,
                clean,
                DateTime.UtcNow
            );

            room.Messages.Add(msg);
            if (room.Messages.Count > 50)
            {
                room.Messages.RemoveAt(0);
            }
            room.UpdatedAt = DateTime.UtcNow;
            return (true, null, msg, ToDto(room));
        }
    }

    public void RegisterConnection(string roomCode, string connectionId, string playerId)
    {
        if (!string.IsNullOrWhiteSpace(connectionId))
        {
            _connectionToRoom[connectionId] = NormalizeCode(roomCode);
        }
    }

    public string? RemoveConnection(string connectionId)
    {
        _connectionToRoom.TryRemove(connectionId, out var code);
        return code;
    }

    private string GenerateRoomCode()
    {
        string code;
        do
        {
            var left = new string(Enumerable.Range(0, 3).Select(_ => CodeChars[Random.Shared.Next(CodeChars.Length)]).ToArray());
            var right = new string(Enumerable.Range(0, 3).Select(_ => CodeChars[Random.Shared.Next(CodeChars.Length)]).ToArray());
            code = $"{left}-{right}";
        } while (_rooms.ContainsKey(code));
        return code;
    }

    private static string NormalizeCode(string code)
    {
        var clean = code.Trim().ToUpperInvariant().Replace(" ", "");
        if (clean.Length == 6 && !clean.Contains('-'))
        {
            return $"{clean[..3]}-{clean[3..]}";
        }
        return clean;
    }

    private static string SanitizeName(string? name)
    {
        var trimmed = (name ?? "Player").Trim();
        trimmed = Regex.Replace(trimmed, @"[<>]", "");
        return trimmed.Length > 24 ? trimmed[..24] : (string.IsNullOrWhiteSpace(trimmed) ? "Player" : trimmed);
    }

    private static string SanitizeChat(string? text)
    {
        var trimmed = (text ?? "").Trim();
        trimmed = Regex.Replace(trimmed, @"[<>]", "");
        return trimmed.Length > 180 ? trimmed[..180] : trimmed;
    }

    private static RoomStateDto ToDto(RoomState room) => new(
        room.RoomCode,
        room.GameSlug,
        room.Difficulty,
        room.AudienceMode,
        room.TeamSize,
        room.ChatEnabled,
        room.Status,
        [.. room.Board],
        room.Rows,
        room.Cols,
        room.CurrentTurnSlot,
        room.WinnerSymbol,
        room.IsDraw,
        room.WinningLine,
        [.. room.Participants],
        [.. room.Messages],
        room.UpdatedAt
    );
}
