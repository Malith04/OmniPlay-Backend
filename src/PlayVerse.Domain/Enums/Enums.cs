namespace PlayVerse.Domain.Enums;

public enum UserRole
{
    Guest,
    Kid,
    Adult,
    Admin
}

public enum AudienceMode
{
    SinglePlayer,
    Versus,
    Group,
    Challenge
}

public enum GameCategory
{
    Board,
    Word,
    Memory,
    Trivia,
    Arcade
}

public enum SessionStatus
{
    Waiting,
    Active,
    Completed,
    Cancelled
}

public enum LetterState
{
    Absent,
    Present,
    Correct
}

public enum Timeframe
{
    Daily,
    AllTime
}

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}
