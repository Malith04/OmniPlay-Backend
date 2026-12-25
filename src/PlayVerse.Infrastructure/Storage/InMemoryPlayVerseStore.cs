using PlayVerse.Application.DTOs;
using PlayVerse.Application.Interfaces;
using PlayVerse.Domain.Entities;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Infrastructure.Storage;

/// <summary>
/// Thread-safe seeded in-memory store behind IPlayVerseStore.
/// Replace with an Entity Framework Core + PostgreSQL implementation later without altering business logic.
/// </summary>
public class InMemoryPlayVerseStore : IPlayVerseStore
{
    private readonly object _lock = new();
    private readonly List<User> _users = [];
    private readonly List<Game> _games = [];
    private readonly List<MatchRecord> _matches = [];
    private readonly List<LeaderboardEntry> _leaderboard = [];

    public InMemoryPlayVerseStore(IPasswordHasher hasher)
    {
        SeedGames();
        SeedUsersAndLeaderboard(hasher);
    }

    private void SeedGames()
    {
        _games.AddRange(
        [
            new Game
            {
                Slug = "animal-memory",
                Title = "Animal Memory Match",
                ShortDescription = "Flip hidden animal cards, train your memory, and earn up to 3 shiny stars!",
                Emoji = "🦁",
                Category = GameCategory.Memory,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Group],
                MinPlayers = 1,
                MaxPlayers = 1,
                SupportsMultiplayer = false,
                IsLiveArcade = false,
                AccentColor = "#f59e0b",
                DifficultyHints = new()
                {
                    [Difficulty.Easy] = "3×4 grid (6 pairs) — relaxed pace",
                    [Difficulty.Medium] = "4×4 classic grid (8 pairs)",
                    [Difficulty.Hard] = "4×5 challenge grid (10 pairs)"
                }
            },
            new Game
            {
                Slug = "tic-tac-toe",
                Title = "Tic-Tac-Toe Arena",
                ShortDescription = "Face smart AI bots or invite friends with a 6-character room code & live chat.",
                Emoji = "⭕",
                Category = GameCategory.Board,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Versus, AudienceMode.Group, AudienceMode.Challenge],
                MinPlayers = 1,
                MaxPlayers = 2,
                SupportsMultiplayer = true,
                IsLiveArcade = false,
                AccentColor = "#38bdf8",
                DifficultyHints = new()
                {
                    [Difficulty.Easy] = "Relaxed AI bot — great for warmups",
                    [Difficulty.Medium] = "Smart tactical AI bot",
                    [Difficulty.Hard] = "Unbeatable Minimax AI"
                }
            },
            new Game
            {
                Slug = "connect-four",
                Title = "Connect Four Challenge",
                ShortDescription = "Gravity-drop 6×7 discs with 4-direction win detection, AI bot, and SignalR rooms.",
                Emoji = "🔴",
                Category = GameCategory.Board,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Versus, AudienceMode.Group, AudienceMode.Challenge],
                MinPlayers = 1,
                MaxPlayers = 2,
                SupportsMultiplayer = true,
                IsLiveArcade = false,
                AccentColor = "#ef4444",
                DifficultyHints = new()
                {
                    [Difficulty.Easy] = "Friendly AI with casual openings",
                    [Difficulty.Medium] = "Balanced blocking & threat AI",
                    [Difficulty.Hard] = "Strategic look-ahead AI"
                }
            },
            new Game
            {
                Slug = "wordle",
                Title = "Wordle Clonester",
                ShortDescription = "Guess the secret 5-letter word in Daily or unlimited Practice mode — server-verified!",
                Emoji = "🟩",
                Category = GameCategory.Word,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Group],
                MinPlayers = 1,
                MaxPlayers = 1,
                SupportsMultiplayer = false,
                IsLiveArcade = false,
                AccentColor = "#10b981",
                DifficultyHints = new()
                {
                    [Difficulty.Easy] = "6 tries + generous bonus points",
                    [Difficulty.Medium] = "Classic 6 tries challenge",
                    [Difficulty.Hard] = "Only 5 tries to crack the word"
                }
            },
            new Game
            {
                Slug = "trivia-duel",
                Title = "Trivia Duel",
                ShortDescription = "Speed-bonus trivia across Romance, Pop Culture, and Kids & Nature with explanations.",
                Emoji = "💞",
                Category = GameCategory.Trivia,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Versus, AudienceMode.Group, AudienceMode.Challenge],
                MinPlayers = 1,
                MaxPlayers = 2,
                SupportsMultiplayer = false,
                IsLiveArcade = false,
                AccentColor = "#ec4899",
                DifficultyHints = new()
                {
                    [Difficulty.Easy] = "20 seconds per question",
                    [Difficulty.Medium] = "15 seconds per question",
                    [Difficulty.Hard] = "10 seconds per question — fast!"
                }
            },
            new Game
            {
                Slug = "park-master",
                Title = "Park Master: Lot Challenge",
                ShortDescription = "Top-down 60fps parking sim with steering, reverse, headlights, tire trails & 4 lots!",
                Emoji = "🚗",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Versus],
                MinPlayers = 1,
                MaxPlayers = 1,
                SupportsMultiplayer = false,
                IsLiveArcade = true,
                AccentColor = "#eab308",
                DifficultyHints = new()
                {
                    [Difficulty.Easy] = "5 allowed bumps per run",
                    [Difficulty.Medium] = "3 allowed bumps per run",
                    [Difficulty.Hard] = "1 bump only — precision parking!"
                }
            },
            new Game
            {
                Slug = "star-rush",
                Title = "Star Rush Arcade",
                ShortDescription = "Catch falling stars & bonus gems, build huge combos, and dodge stormy clouds!",
                Emoji = "🌟",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Group],
                MinPlayers = 1,
                MaxPlayers = 1,
                SupportsMultiplayer = false,
                IsLiveArcade = true,
                AccentColor = "#a855f7",
                DifficultyHints = new()
                {
                    [Difficulty.Easy] = "5 hearts & gentle falling speed",
                    [Difficulty.Medium] = "3 hearts & lively star showers",
                    [Difficulty.Hard] = "2 hearts & lightning-fast storm clouds"
                }
            },
            new Game
            {
                Slug = "turbo-brick-breaker",
                Title = "Turbo Brick Breaker",
                ShortDescription = "Neon breakout with multi-hit bricks, angled paddle physics, WIDE & 2X multi-ball!",
                Emoji = "🧱",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Versus],
                MinPlayers = 1,
                MaxPlayers = 1,
                SupportsMultiplayer = false,
                IsLiveArcade = true,
                AccentColor = "#06b6d4",
                DifficultyHints = new()
                {
                    [Difficulty.Easy] = "Wide paddle & 5 balls",
                    [Difficulty.Medium] = "Balanced speed & 3 balls",
                    [Difficulty.Hard] = "Fast neon ball & compact paddle"
                }
            },
            new Game
            {
                Slug = "temple-dash-3d",
                Title = "Temple Dash 3D",
                ShortDescription = "Sprint through ancient jungle ruins! Jump, slide, dodge idols & collect gold in 3D.",
                Emoji = "🏃",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Versus],
                MinPlayers = 1, MaxPlayers = 1, SupportsMultiplayer = false, IsLiveArcade = true, AccentColor = "#f59e0b"
            },
            new Game
            {
                Slug = "metro-surfer-3d",
                Title = "Metro Surfer 3D",
                ShortDescription = "Dodge rushing 3D subway trains, jump barriers & ride coin arcs at full speed!",
                Emoji = "🚇",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Group],
                MinPlayers = 1, MaxPlayers = 1, SupportsMultiplayer = false, IsLiveArcade = true, AccentColor = "#38bdf8"
            },
            new Game
            {
                Slug = "highway-racer-3d",
                Title = "Highway Racer 3D",
                ShortDescription = "Weave through 4-lane sunset traffic, hit Nitro Boost & stack Near-Miss +100 combos!",
                Emoji = "🏎️",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Versus, AudienceMode.Challenge],
                MinPlayers = 1, MaxPlayers = 1, SupportsMultiplayer = false, IsLiveArcade = true, AccentColor = "#fb7185"
            },
            new Game
            {
                Slug = "moto-rider-3d",
                Title = "Moto Rider 3D",
                ShortDescription = "First-person superbike cockpit! Lean through dense highway traffic at 250+ km/h.",
                Emoji = "🏍️",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Versus, AudienceMode.Challenge],
                MinPlayers = 1, MaxPlayers = 1, SupportsMultiplayer = false, IsLiveArcade = true, AccentColor = "#eab308"
            },
            new Game
            {
                Slug = "sky-jet-3d",
                Title = "Sky Jet 3D",
                ShortDescription = "Bank your supersonic jet through glowing canyon booster rings & sonic speed lines!",
                Emoji = "✈️",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Group],
                MinPlayers = 1, MaxPlayers = 1, SupportsMultiplayer = false, IsLiveArcade = true, AccentColor = "#22d3ee"
            },
            new Game
            {
                Slug = "neon-drift-3d",
                Title = "Neon Drift 3D",
                ShortDescription = "Synthwave outrun highway beneath a retro neon sun — drift, boost & survive!",
                Emoji = "🌆",
                Category = GameCategory.Arcade,
                Audiences = [AudienceMode.SinglePlayer, AudienceMode.Challenge, AudienceMode.Versus],
                MinPlayers = 1, MaxPlayers = 1, SupportsMultiplayer = false, IsLiveArcade = true, AccentColor = "#e879f9"
            }
        ]);
    }

    private void SeedUsersAndLeaderboard(IPasswordHasher hasher)
    {
        var defaultPin = hasher.Hash("1234");

        var gamer = new User
        {
            Email = "gamer@playverse.com",
            DisplayName = "Alex Vega",
            PasswordHash = hasher.Hash("Gamer123!"),
            Role = UserRole.Adult,
            ParentPinHash = defaultPin,
            Profile = new Profile
            {
                AvatarEmoji = "⚡",
                EloRating = 1280,
                TotalPoints = 6420,
                TotalGamesPlayed = 18,
                TotalWins = 13,
                StarsEarned = 14,
                PreferredAudience = AudienceMode.Versus
            }
        };
        gamer.Profile.UserId = gamer.Id;

        var kiddo = new User
        {
            Email = "kiddo@playverse.com",
            DisplayName = "Sunny Sam",
            PasswordHash = hasher.Hash("Kid123!"),
            Role = UserRole.Kid,
            ParentPinHash = defaultPin,
            Profile = new Profile
            {
                AvatarEmoji = "🧸",
                EloRating = 1090,
                TotalPoints = 3150,
                TotalGamesPlayed = 12,
                TotalWins = 9,
                StarsEarned = 27,
                PreferredAudience = AudienceMode.SinglePlayer
            }
        };
        kiddo.Profile.UserId = kiddo.Id;

        var admin = new User
        {
            Email = "admin@playverse.com",
            DisplayName = "OmniPlay Admin",
            PasswordHash = hasher.Hash("Admin123!"),
            Role = UserRole.Admin,
            ParentPinHash = defaultPin,
            Profile = new Profile
            {
                AvatarEmoji = "👑",
                EloRating = 1410,
                TotalPoints = 9850,
                TotalGamesPlayed = 24,
                TotalWins = 20,
                StarsEarned = 32,
                PreferredAudience = AudienceMode.Group
            }
        };
        admin.Profile.UserId = admin.Id;

        _users.AddRange([gamer, kiddo, admin]);

        // Seed realistic initial leaderboard records
        SeedEntry(gamer, "wordle", "Wordle Clonester", Difficulty.Hard, 480, 1056, true, 35, 0, "Solved in 3/5 tries");
        SeedEntry(admin, "connect-four", "Connect Four Challenge", Difficulty.Hard, 420, 924, true, 35, 0, "4-in-a-row diagonal win");
        SeedEntry(kiddo, "animal-memory", "Animal Memory Match", Difficulty.Easy, 660, 660, true, 12, 3, "3-star memory clear!");
        SeedEntry(kiddo, "star-rush", "Star Rush Arcade", Difficulty.Medium, 540, 810, true, 22, 3, "Caught 24 stars & 4 gems");
        SeedEntry(gamer, "turbo-brick-breaker", "Turbo Brick Breaker", Difficulty.Hard, 710, 1562, true, 35, 0, "Cleared level 3 neon wall");
        SeedEntry(admin, "park-master", "Park Master: Lot Challenge", Difficulty.Medium, 580, 870, true, 22, 3, "Parked cleanly in 4 lots");
        SeedEntry(gamer, "trivia-duel", "Trivia Duel", Difficulty.Medium, 620, 930, true, 22, 2, "5/6 questions correct");
        SeedEntry(admin, "tic-tac-toe", "Tic-Tac-Toe Arena", Difficulty.Hard, 300, 660, true, 35, 0, "Beat Minimax? Draw streak!");
    }

    private void SeedEntry(User user, string gameSlug, string gameTitle, Difficulty diff, int raw, int finalScore, bool won, int eloDelta, int stars, string summary)
    {
        _matches.Add(new MatchRecord
        {
            UserId = user.Id,
            DisplayName = user.DisplayName,
            GameSlug = gameSlug,
            GameTitle = gameTitle,
            Difficulty = diff,
            RawScore = raw,
            FinalScore = finalScore,
            Multiplier = diff == Difficulty.Hard ? 2.2 : diff == Difficulty.Medium ? 1.5 : 1.0,
            Won = won,
            EloDelta = eloDelta,
            EloAfter = user.Profile.EloRating,
            StarsAwarded = stars,
            Summary = summary,
            PlayedAt = DateTime.UtcNow.AddMinutes(-Random.Shared.Next(15, 240))
        });

        _leaderboard.Add(new LeaderboardEntry
        {
            GameSlug = gameSlug,
            UserId = user.Id,
            DisplayName = user.DisplayName,
            AvatarEmoji = user.Profile.AvatarEmoji,
            Difficulty = diff,
            Score = finalScore,
            EloRating = user.Profile.EloRating,
            Won = won,
            RecordedAt = DateTime.UtcNow.AddMinutes(-Random.Shared.Next(10, 180))
        });
    }

    public User? GetUserByEmail(string email)
    {
        lock (_lock)
        {
            return _users.FirstOrDefault(u => u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }

    public User? GetUserById(Guid id)
    {
        lock (_lock)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }
    }

    public IReadOnlyList<User> GetAllUsers()
    {
        lock (_lock)
        {
            return _users.ToList();
        }
    }

    public User CreateUser(User user)
    {
        lock (_lock)
        {
            user.Profile.UserId = user.Id;
            _users.Add(user);
            return user;
        }
    }

    public void UpdateUser(User user)
    {
        lock (_lock)
        {
            var idx = _users.FindIndex(u => u.Id == user.Id);
            if (idx >= 0) _users[idx] = user;
        }
    }

    public IReadOnlyList<Game> GetGames(AudienceMode? audience = null)
    {
        lock (_lock)
        {
            if (audience is null) return _games.ToList();
            return _games.Where(g => g.Audiences.Contains(audience.Value)).ToList();
        }
    }

    public Game? GetGameBySlug(string slug)
    {
        lock (_lock)
        {
            return _games.FirstOrDefault(g => g.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
        }
    }

    public MatchRecord AddMatchRecord(MatchRecord record, LeaderboardEntry leaderboardEntry)
    {
        lock (_lock)
        {
            _matches.Insert(0, record);
            _leaderboard.Add(leaderboardEntry);
            return record;
        }
    }

    public IReadOnlyList<MatchRecord> GetMatchesByUser(Guid userId, int limit = 50)
    {
        lock (_lock)
        {
            return _matches
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.PlayedAt)
                .Take(limit)
                .ToList();
        }
    }

    public IReadOnlyList<LeaderboardEntry> GetLeaderboard(string gameSlug, Timeframe timeframe, Difficulty? difficulty, int limit = 50)
    {
        lock (_lock)
        {
            IEnumerable<LeaderboardEntry> query = _leaderboard;
            if (!gameSlug.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(e => e.GameSlug.Equals(gameSlug, StringComparison.OrdinalIgnoreCase));
            }

            if (timeframe == Timeframe.Daily)
            {
                var since = DateTime.UtcNow.Date;
                query = query.Where(e => e.RecordedAt >= since);
            }

            if (difficulty.HasValue)
            {
                query = query.Where(e => e.Difficulty == difficulty.Value);
            }

            return query
                .OrderByDescending(e => e.Score)
                .ThenByDescending(e => e.EloRating)
                .Take(limit)
                .ToList();
        }
    }

    public IReadOnlyList<GlobalRankRowDto> GetGlobalRankings(int limit = 50)
    {
        lock (_lock)
        {
            return _users
                .OrderByDescending(u => u.Profile.EloRating)
                .ThenByDescending(u => u.Profile.TotalPoints)
                .Take(limit)
                .Select((u, i) => new GlobalRankRowDto(
                    i + 1,
                    u.Id,
                    u.DisplayName,
                    u.Profile.AvatarEmoji,
                    u.Role,
                    u.Profile.EloRating,
                    u.Profile.TotalPoints,
                    u.Profile.TotalGamesPlayed,
                    u.Profile.TotalWins,
                    u.Profile.StarsEarned
                ))
                .ToList();
        }
    }

    public int GetGlobalRank(Guid userId)
    {
        var rankings = GetGlobalRankings(1000);
        var found = rankings.FirstOrDefault(r => r.UserId == userId);
        return found?.Rank ?? rankings.Count + 1;
    }
}
