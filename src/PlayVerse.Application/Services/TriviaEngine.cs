using PlayVerse.Application.DTOs;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Application.Services;

public class TriviaEngine
{
    private sealed record TriviaItem(string Id, string Topic, string Question, List<string> Options, int CorrectIndex, string Explanation);

    private static readonly List<TriviaItem> QuestionBank =
    [
        // Couples & Romance
        new("cr-1", "Couples & Romance", "In a classic love language framework, how many primary love languages are there?", ["3", "5", "7", "4"], 1, "Gary Chapman introduced 5 love languages: Words of Affirmation, Acts of Service, Receiving Gifts, Quality Time, and Physical Touch."),
        new("cr-2", "Couples & Romance", "Which Italian city is famously known as the setting of Shakespeare's Romeo and Juliet?", ["Venice", "Verona", "Florence", "Milan"], 1, "Verona hosts Juliet's Balcony, attracting millions of romantic visitors each year."),
        new("cr-3", "Couples & Romance", "What flower is most traditionally associated with expressing deep love?", ["Sunflower", "Tulip", "Red Rose", "Daisy"], 2, "Red roses have symbolized passion and enduring love since ancient times."),
        new("cr-4", "Couples & Romance", "What is a traditional gift for a 25th wedding anniversary?", ["Gold", "Silver", "Pearl", "Diamond"], 1, "The 25th anniversary is known as the Silver Jubilee."),
        new("cr-5", "Couples & Romance", "In which city does the iconic 'Love Lock Bridge' (Pont des Arts) stand?", ["Rome", "Paris", "Prague", "Vienna"], 1, "Paris's Pont des Arts pedestrian bridge became world-famous for couples clipping padlocks along its railings."),
        new("cr-6", "Couples & Romance", "What hormone is often called the 'cuddle hormone' because it promotes bonding?", ["Adrenaline", "Oxytocin", "Cortisol", "Melatonin"], 1, "Oxytocin plays a major role in social bonding, trust, and closeness."),

        // Pop Culture & Gaming
        new("pg-1", "Pop Culture & Gaming", "What is the best-selling video game of all time?", ["Tetris", "Minecraft", "Grand Theft Auto V", "Wii Sports"], 1, "Minecraft has sold over 300 million copies across all platforms."),
        new("pg-2", "Pop Culture & Gaming", "Which classic arcade character loves eating power pellets and dodging four ghosts?", ["Sonic", "Mario", "Pac-Man", "Kirby"], 2, "Pac-Man debuted in 1980 and became a timeless arcade icon."),
        new("pg-3", "Pop Culture & Gaming", "In The Legend of Zelda, what is the name of the main playable hero?", ["Zelda", "Link", "Ganon", "Epona"], 1, "Zelda is the princess; the courageous hero you play as is Link!"),
        new("pg-4", "Pop Culture & Gaming", "Which company created the PlayStation console?", ["Nintendo", "Sega", "Sony", "Atari"], 2, "Sony launched the original PlayStation in 1994."),
        new("pg-5", "Pop Culture & Gaming", "What color is Sonic the Hedgehog?", ["Red", "Blue", "Yellow", "Green"], 1, "Sonic is famous for his bright blue spikes and supersonic speed."),
        new("pg-6", "Pop Culture & Gaming", "Which board game lets players buy Boardwalk and collect $200 passing GO?", ["Risk", "Clue", "Monopoly", "Catan"], 2, "Monopoly has been a family game-night favorite since 1935."),

        // Kids & Nature
        new("kn-1", "Kids & Nature", "Which planet in our solar system is known as the Red Planet?", ["Venus", "Mars", "Jupiter", "Saturn"], 1, "Mars gets its reddish tint from iron oxide (rust) on its surface."),
        new("kn-2", "Kids & Nature", "What is the largest living land animal on Earth?", ["Giraffe", "African Elephant", "Hippo", "Polar Bear"], 1, "African elephants can weigh up to 6 tons and stand over 10 feet tall!"),
        new("kn-3", "Kids & Nature", "How many legs does an octopus have?", ["6", "8", "10", "12"], 1, "An octopus has 8 arms—each packed with clever neurons!"),
        new("kn-4", "Kids & Nature", "What do caterpillars transform into?", ["Beetles", "Butterflies", "Dragonflies", "Ants"], 1, "Through metamorphosis inside a chrysalis, caterpillars become butterflies."),
        new("kn-5", "Kids & Nature", "Which ocean is the largest on Earth?", ["Atlantic", "Indian", "Arctic", "Pacific"], 3, "The Pacific Ocean covers about one-third of Earth's surface."),
        new("kn-6", "Kids & Nature", "What gas do trees absorb from the air that helps keep Earth cool?", ["Carbon Dioxide", "Helium", "Neon", "Argon"], 0, "Trees absorb carbon dioxide and release fresh oxygen through photosynthesis.")
    ];

    public static int GetTimeLimit(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => 20,
        Difficulty.Medium => 15,
        Difficulty.Hard => 10,
        _ => 15
    };

    public TriviaDeckResponse GetDeck(string? topic, Difficulty difficulty)
    {
        var normalized = string.IsNullOrWhiteSpace(topic) ? "All" : topic.Trim();
        var filtered = normalized.Equals("All", StringComparison.OrdinalIgnoreCase)
            ? QuestionBank
            : QuestionBank.Where(q => q.Topic.Contains(normalized, StringComparison.OrdinalIgnoreCase)).ToList();

        if (filtered.Count == 0) filtered = QuestionBank;

        var timeLimit = GetTimeLimit(difficulty);
        var rng = new Random();
        var deck = filtered
            .OrderBy(_ => rng.Next())
            .Take(6)
            .Select(q => new TriviaQuestionDto(q.Id, q.Topic, q.Question, q.Options, timeLimit))
            .ToList();

        return new TriviaDeckResponse(normalized, difficulty, timeLimit, deck);
    }

    public TriviaAnswerResponse SubmitAnswer(TriviaAnswerRequest request)
    {
        var item = QuestionBank.FirstOrDefault(q => q.Id == request.QuestionId);
        if (item is null)
        {
            return new TriviaAnswerResponse(false, 0, 0, 0, 0, "Question not found.");
        }

        var isCorrect = request.SelectedIndex == item.CorrectIndex;
        var maxTime = GetTimeLimit(request.Difficulty);
        var clampedRemaining = Math.Clamp(request.RemainingSeconds, 0, maxTime);

        var basePoints = isCorrect ? 100 : 0;
        var speedBonus = isCorrect ? (int)Math.Round((clampedRemaining / maxTime) * 50) : 0;

        return new TriviaAnswerResponse(isCorrect, item.CorrectIndex, basePoints, speedBonus, basePoints + speedBonus, item.Explanation);
    }
}
