using PlayVerse.Domain.Enums;

namespace PlayVerse.Application.DTOs;

// Auth
public record RegisterRequest(string Email, string Password, string DisplayName, UserRole Role = UserRole.Adult, string AvatarEmoji = "🎮", string? ParentPin = null);
public record LoginRequest(string Email, string Password);
public record UserDto(Guid Id, string Email, string DisplayName, UserRole Role, string AvatarEmoji, int EloRating, int TotalPoints, int TotalGamesPlayed, int TotalWins, int StarsEarned, AudienceMode PreferredAudience);
public record AuthResponse(string Token, UserDto User);

// Parental Control
public record VerifyPinRequest(string Pin);
public record VerifyPinResponse(bool Valid, string Message);

// Sessions / Rooms
public record CreateSessionRequest(string GameSlug, Difficulty Difficulty = Difficulty.Medium, AudienceMode AudienceMode = AudienceMode.Versus, int TeamSize = 1, string? DisplayName = null, string? AvatarEmoji = null);
public record JoinSessionRequest(string RoomCode, string? DisplayName = null, string? AvatarEmoji = null);
public record SessionResponse(string RoomCode, string GameSlug, Difficulty Difficulty, AudienceMode AudienceMode, int TeamSize, SessionStatus Status, List<ParticipantDto> Participants, bool ChatEnabled);
public record ParticipantDto(string PlayerId, string DisplayName, string AvatarEmoji, int Slot, int Score, bool IsBot);

// Wordle
public record WordleGuessRequest(string SessionId, string Guess, Difficulty Difficulty = Difficulty.Medium, bool IsDaily = true);
public record LetterResultDto(char Letter, LetterState State);
public record WordleGuessResponse(bool Valid, string? Error, List<LetterResultDto> Letters, bool IsWon, bool IsGameOver, int AttemptsUsed, int MaxAttempts, string? SecretWord);
public record WordlePracticeStartRequest(Difficulty Difficulty = Difficulty.Medium);
public record WordlePracticeStartResponse(string SessionId, int WordLength, int MaxAttempts, Difficulty Difficulty);
public record WordleDailyInfoResponse(string DateKey, string SessionId, int WordLength, int MaxAttempts, int PuzzleNumber);

// Memory
public record MemoryStartRequest(Difficulty Difficulty = Difficulty.Medium);
public record MemoryCardDto(int Id, bool IsFlipped, bool IsMatched, string? Icon);
public record MemoryStartResponse(string SessionId, int Rows, int Cols, int TotalPairs, Difficulty Difficulty, List<MemoryCardDto> Cards);
public record MemoryFlipRequest(string SessionId, int CardId);
public record MemoryFlipResponse(bool Valid, string? Error, int CardId, string Icon, bool TurnResolved, bool IsMatch, bool IsCompleted, int Moves, int MatchedPairs, int TotalPairs, int StarsAwarded, int Score, List<int> ResetCardIds);

// Trivia
public record TriviaDeckResponse(string Topic, Difficulty Difficulty, int TimePerQuestionSeconds, List<TriviaQuestionDto> Questions);
public record TriviaQuestionDto(string Id, string Topic, string Question, List<string> Options, int TimeLimitSeconds);
public record TriviaAnswerRequest(string QuestionId, int SelectedIndex, double RemainingSeconds, Difficulty Difficulty = Difficulty.Medium);
public record TriviaAnswerResponse(bool Correct, int CorrectIndex, int BasePoints, int SpeedBonus, int TotalPoints, string Explanation);

// Leaderboard & Matches
public record SubmitMatchRequest(string GameSlug, Difficulty Difficulty, int RawScore, bool Won, int StarsAwarded = 0, string Summary = "");
public record MatchRecordDto(Guid Id, string GameSlug, string GameTitle, Difficulty Difficulty, int RawScore, int FinalScore, double Multiplier, bool Won, int EloDelta, int EloAfter, int StarsAwarded, string Summary, DateTime PlayedAt);
public record SubmitMatchResponse(MatchRecordDto Match, UserDto UpdatedUser, int GlobalRank);
public record LeaderboardRowDto(int Rank, Guid UserId, string DisplayName, string AvatarEmoji, Difficulty Difficulty, int Score, int EloRating, bool Won, DateTime RecordedAt);
public record GlobalRankRowDto(int Rank, Guid UserId, string DisplayName, string AvatarEmoji, UserRole Role, int EloRating, int TotalPoints, int TotalGamesPlayed, int TotalWins, int StarsEarned);
public record MyMatchesResponse(int GlobalRank, UserDto User, List<MatchRecordDto> Matches);

// Realtime Rooms
public record ChatMessageDto(string Id, string SenderName, string AvatarEmoji, string Text, DateTime SentAt);
public record RoomMoveDto(string RoomCode, int Index, string PlayerId);
public record RoomStateDto(
    string RoomCode,
    string GameSlug,
    Difficulty Difficulty,
    AudienceMode AudienceMode,
    int TeamSize,
    bool ChatEnabled,
    string Status,
    string[] Board,
    int Rows,
    int Cols,
    int CurrentTurnSlot,
    string? WinnerSymbol,
    bool IsDraw,
    int[]? WinningLine,
    List<ParticipantDto> Participants,
    List<ChatMessageDto> Messages,
    DateTime UpdatedAt
);
