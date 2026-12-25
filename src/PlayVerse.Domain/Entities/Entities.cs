using PlayVerse.Domain.Enums;

namespace PlayVerse.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Adult;
    public string ParentPinHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Profile Profile { get; set; } = new();
}

public class Profile
{
    public Guid UserId { get; set; }
    public string AvatarEmoji { get; set; } = "🎮";
    public int EloRating { get; set; } = 1000;
    public int TotalPoints { get; set; } = 0;
    public int TotalGamesPlayed { get; set; } = 0;
    public int TotalWins { get; set; } = 0;
    public int StarsEarned { get; set; } = 0;
    public AudienceMode PreferredAudience { get; set; } = AudienceMode.SinglePlayer;
}

public class Game
{
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Emoji { get; set; } = "🎮";
    public GameCategory Category { get; set; }
    public List<AudienceMode> Audiences { get; set; } = [];
    public int MinPlayers { get; set; } = 1;
    public int MaxPlayers { get; set; } = 2;
    public bool SupportsMultiplayer { get; set; }
    public bool IsLiveArcade { get; set; }
    public string AccentColor { get; set; } = "#6366f1";
    public Dictionary<Difficulty, string> DifficultyHints { get; set; } = new();
}

public class GameSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RoomCode { get; set; } = string.Empty;
    public string GameSlug { get; set; } = string.Empty;
    public Difficulty Difficulty { get; set; } = Difficulty.Medium;
    public AudienceMode AudienceMode { get; set; } = AudienceMode.Versus;
    public int TeamSize { get; set; } = 1; // 1..10 for 1v1 up to 10v10
    public SessionStatus Status { get; set; } = SessionStatus.Waiting;
    public List<GameParticipant> Participants { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}

public class GameParticipant
{
    public string PlayerId { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string AvatarEmoji { get; set; } = "🙂";
    public int Slot { get; set; }
    public int Score { get; set; }
    public bool IsBot { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

public class LeaderboardEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string GameSlug { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string AvatarEmoji { get; set; } = "🎮";
    public Difficulty Difficulty { get; set; } = Difficulty.Medium;
    public int Score { get; set; }
    public int EloRating { get; set; }
    public bool Won { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}

public class MatchRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string GameSlug { get; set; } = string.Empty;
    public string GameTitle { get; set; } = string.Empty;
    public Difficulty Difficulty { get; set; } = Difficulty.Medium;
    public int RawScore { get; set; }
    public int FinalScore { get; set; }
    public double Multiplier { get; set; } = 1.0;
    public bool Won { get; set; }
    public int EloDelta { get; set; }
    public int EloAfter { get; set; }
    public int StarsAwarded { get; set; }
    public string Summary { get; set; } = string.Empty;
    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;
}
