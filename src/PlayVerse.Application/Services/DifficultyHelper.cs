using PlayVerse.Domain.Enums;

namespace PlayVerse.Application.Services;

public static class DifficultyHelper
{
    public static double GetMultiplier(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => 1.0,
        Difficulty.Medium => 1.5,
        Difficulty.Hard => 2.2,
        _ => 1.0
    };

    public static int GetWinElo(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => 12,
        Difficulty.Medium => 22,
        Difficulty.Hard => 35,
        _ => 12
    };

    public static int GetLossElo(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => -6,
        Difficulty.Medium => -10,
        Difficulty.Hard => -14,
        _ => -6
    };

    public static int CalculateFinalScore(int rawScore, Difficulty difficulty)
    {
        var clamped = Math.Max(0, rawScore);
        return (int)Math.Round(clamped * GetMultiplier(difficulty));
    }
}
