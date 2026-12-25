using System.Collections.Concurrent;
using PlayVerse.Application.DTOs;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Application.Services;

public class MemoryEngine
{
    private static readonly string[] AnimalIcons =
    [
        "🦁", "🐼", "🦊", "🐸", "🐧", "🐨", "🐯", "🦄", "🐙", "🦉",
        "🐢", "🐬", "🐝", "🦋", "🦒", "🐘"
    ];

    private sealed class MemoryCardState
    {
        public int Id { get; init; }
        public required string Icon { get; init; }
        public bool IsMatched { get; set; }
    }

    private sealed class MemorySession
    {
        public required Difficulty Difficulty { get; init; }
        public required List<MemoryCardState> Cards { get; init; }
        public int? PendingFirstCardId { get; set; }
        public int Moves { get; set; }
        public int MatchedPairs { get; set; }
        public int TotalPairs { get; init; }
    }

    private readonly ConcurrentDictionary<string, MemorySession> _sessions = new();
    private readonly Random _rng = new();

    public MemoryStartResponse StartGame(Difficulty difficulty)
    {
        var (rows, cols) = difficulty switch
        {
            Difficulty.Easy => (3, 4),   // 6 pairs
            Difficulty.Medium => (4, 4), // 8 pairs
            Difficulty.Hard => (4, 5),   // 10 pairs
            _ => (4, 4)
        };

        var totalPairs = (rows * cols) / 2;
        var chosenIcons = AnimalIcons.OrderBy(_ => _rng.Next()).Take(totalPairs).ToList();
        var deck = chosenIcons.Concat(chosenIcons)
            .OrderBy(_ => _rng.Next())
            .Select((icon, index) => new MemoryCardState { Id = index, Icon = icon })
            .ToList();

        var sessionId = $"mem-{Guid.NewGuid():N}";
        _sessions[sessionId] = new MemorySession
        {
            Difficulty = difficulty,
            Cards = deck,
            TotalPairs = totalPairs
        };

        var clientCards = deck.Select(c => new MemoryCardDto(c.Id, false, false, null)).ToList();
        return new MemoryStartResponse(sessionId, rows, cols, totalPairs, difficulty, clientCards);
    }

    public MemoryFlipResponse FlipCard(MemoryFlipRequest request)
    {
        if (!_sessions.TryGetValue(request.SessionId, out var session))
        {
            return new MemoryFlipResponse(false, "Session not found. Please start a new game.", request.CardId, "", false, false, false, 0, 0, 0, 0, 0, []);
        }

        lock (session)
        {
            var card = session.Cards.FirstOrDefault(c => c.Id == request.CardId);
            if (card is null)
            {
                return new MemoryFlipResponse(false, "Invalid card ID.", request.CardId, "", false, false, false, session.Moves, session.MatchedPairs, session.TotalPairs, 0, 0, []);
            }

            if (card.IsMatched)
            {
                return new MemoryFlipResponse(false, "Card already matched.", request.CardId, card.Icon, false, false, false, session.Moves, session.MatchedPairs, session.TotalPairs, 0, 0, []);
            }

            if (session.PendingFirstCardId == card.Id)
            {
                return new MemoryFlipResponse(false, "Pick a different second card.", request.CardId, card.Icon, false, false, false, session.Moves, session.MatchedPairs, session.TotalPairs, 0, 0, []);
            }

            if (session.PendingFirstCardId is null)
            {
                session.PendingFirstCardId = card.Id;
                return new MemoryFlipResponse(true, null, card.Id, card.Icon, false, false, false, session.Moves, session.MatchedPairs, session.TotalPairs, 0, 0, []);
            }

            var firstCard = session.Cards.First(c => c.Id == session.PendingFirstCardId.Value);
            session.PendingFirstCardId = null;
            session.Moves++;

            if (firstCard.Icon == card.Icon)
            {
                firstCard.IsMatched = true;
                card.IsMatched = true;
                session.MatchedPairs++;

                var completed = session.MatchedPairs >= session.TotalPairs;
                var stars = completed ? CalculateStars(session.Moves, session.TotalPairs) : 0;
                var score = completed ? Math.Max(100, (session.TotalPairs * 120) - Math.Max(0, session.Moves - session.TotalPairs) * 20) : session.MatchedPairs * 50;

                return new MemoryFlipResponse(true, null, card.Id, card.Icon, true, true, completed, session.Moves, session.MatchedPairs, session.TotalPairs, stars, score, []);
            }

            return new MemoryFlipResponse(true, null, card.Id, card.Icon, true, false, false, session.Moves, session.MatchedPairs, session.TotalPairs, 0, session.MatchedPairs * 50, [firstCard.Id, card.Id]);
        }
    }

    private static int CalculateStars(int moves, int totalPairs)
    {
        if (moves <= totalPairs + 3) return 3;
        if (moves <= totalPairs * 2) return 2;
        return 1;
    }
}
