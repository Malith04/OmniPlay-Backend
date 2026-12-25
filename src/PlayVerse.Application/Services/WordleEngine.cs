using System.Collections.Concurrent;
using PlayVerse.Application.DTOs;
using PlayVerse.Domain.Enums;

namespace PlayVerse.Application.Services;

public class WordleEngine
{
    private static readonly string[] AnswerWords = new[]
    {
        "APPLE", "BRAVE", "CHAIR", "DANCE", "EAGLE", "FLAME", "GRAPE", "HAPPY", "INDEX", "JELLY",
        "LEMON", "MAGIC", "NOBLE", "OCEAN", "PIANO", "QUEST", "RIVER", "SMILE", "TIGER", "UNION",
        "VIVID", "WATER", "YACHT", "ZEBRA", "ANGEL", "BLEND", "CLOUD", "DREAM", "EMBER", "FROST",
        "GLIDE", "HEART", "IVORY", "JOKER", "KARMA", "LIGHT", "MIRTH", "NIGHT", "ORBIT", "PEARL",
        "QUICK", "ROBOT", "SHINE", "TRAIN", "ULTRA", "VALOR", "WHALE", "YOUTH", "AMBER", "BLOOM",
        "CRISP", "DELTA", "EPOCH", "FAITH", "GIANT", "HONEY", "IDEAL", "JOLLY", "KOALA", "LUNAR",
        "MELON", "NINJA", "OLIVE", "PRIZE", "QUILT", "ROYAL", "SPARK", "TEMPO", "UMBRA", "VERSE",
        "WORLD", "CRANE", "SLATE", "STARE", "AUDIO", "ROUTE", "HOUSE", "LIGHT", "PLANT", "STONE",
        "BREAD", "EARTH", "FRUIT", "GREEN", "MUSIC", "PAPER", "PARTY", "PEACE", "POWER", "QUIET",
        "RADIO", "SCALE", "SCORE", "SHAPE", "SMART", "SOUND", "SPACE", "SPEED", "STAGE", "STARR",
        "STORM", "STORY", "STYLE", "SUGAR", "SUPER", "SWEET", "TABLE", "TASTE", "THINK", "TOWER",
        "TRACK", "TREND", "TRUST", "UNITY", "VALUE", "VOICE", "WATCH", "WHEAT", "WHEEL", "WINGS",
        "BEACH", "BERRY", "BRICK", "CANDY", "CHARM", "CHESS", "CLEAN", "CLOCK", "COAST", "CORAL",
        "CRAFT", "CROWN", "DAISY", "DEPTH", "DONUT", "DRIVE", "EVENT", "FIELD", "FLASH", "FLEET",
        "FLOAT", "FLORA", "FOCUS", "FORCE", "FRAME", "FRESH", "GAMES", "GHOST", "GLORY", "GRACE",
        "GRAND", "GRASS", "GREAT", "GROUP", "GUIDE", "HAVEN", "HORSE", "IMAGE", "JUICE", "LEVEL",
        "LOVER", "LUCKY", "MAPLE", "MARCH", "MATCH", "METAL", "MIGHT", "MODEL", "MONEY", "MOUNT",
        "MOVIE", "NORTH", "NOVEL", "NURSE", "OASIS", "OPERA", "PAINT", "PATCH", "PAUSE", "PEACH",
        "PHONE", "PHOTO", "PILOT", "PIZZA", "PLACE", "PLANE", "PLATE", "POINT", "PRIDE", "PRIME",
        "PULSE", "QUEEN", "RADAR", "RANGE", "REACH", "READY", "RHYME", "RIDER", "RIDGE", "RIGHT",
        "ROAST", "ROUND", "SENSE", "SHADE", "SHELL", "SHIFT", "SHIRT", "SHORE", "SHORT", "SIGHT",
        "SILKY", "SKILL", "SLEEP", "SLICE", "SLIDE", "SOLID", "SOLVE", "SOUTH", "SPICE", "SPOON",
        "SPORT", "STACK", "STAFF", "STAND", "STEAM", "STEEL", "STICK", "STOCK", "STORE", "STUDY",
        "SUNNY", "SWIFT", "SWING", "TEACH", "THANK", "THEME", "TIGHT", "TIMER", "TITLE", "TODAY",
        "TOKEN", "TOPIC", "TOUCH", "TOUGH", "TRACE", "TRAIL", "TREAT", "TRICK", "TRUTH", "TULIP",
        "UPPER", "URBAN", "USUAL", "VISIT", "VITAL", "WAGON", "WAVES", "WHITE", "WHOLE", "WINDY",
        "WORTH", "WRIST", "WRITE", "YOUNG", "ZESTY", "ADORE", "AGILE", "ALARM", "ALERT", "ALLEY"
    }.Where(w => w.Length == 5).Distinct().ToArray();

    private static readonly HashSet<string> ValidDictionary = new(AnswerWords.Concat(
    [
        "ABOUT", "ABOVE", "ABUSE", "ACTOR", "ACUTE", "ADMIT", "ADOPT", "ADULT", "AFTER", "AGAIN",
        "AGENT", "AGREE", "AHEAD", "AISLE", "ALIKE", "ALIVE", "ALLOW", "ALONE", "ALONG", "ALTER",
        "AMONG", "ANGER", "ANGLE", "ANGRY", "APART", "ARENA", "ARGUE", "ARISE", "ARRAY", "ASIDE",
        "ASSET", "ATTIC", "AVOID", "AWAKE", "AWARD", "AWARE", "BADGE", "BASIC", "BASIN", "BASIS",
        "BEGIN", "BEING", "BELOW", "BENCH", "BIRTH", "BLACK", "BLADE", "BLAME", "BLANK", "BLAST",
        "BLESS", "BLIND", "BLOCK", "BOARD", "BOOST", "BOOTH", "BOUND", "BRAIN", "BRAND", "BRASS",
        "BREAK", "BREED", "BRIEF", "BRING", "BROAD", "BROKE", "BROWN", "BRUSH", "BUILD", "BUNCH",
        "BURST", "BUYER", "CABIN", "CABLE", "CAMEL", "CARRY", "CARVE", "CATCH", "CAUSE", "CHAIN",
        "CHART", "CHASE", "CHEAP", "CHECK", "CHEER", "CHEST", "CHIEF", "CHILD", "CHILL", "CHINA",
        "CHOIR", "CHOSE", "CIVIL", "CLAIM", "CLASS", "CLEAR", "CLERK", "CLICK", "CLIMB", "CLOSE",
        "COACH", "COLOR", "COMBO", "COMET", "COMIC", "COUNT", "COURT", "COVER", "CRASH", "CRAZY",
        "CREAM", "CRIME", "CROSS", "CROWD", "CRUDE", "CURVE", "CYCLE", "DAILY", "DATED", "DEALT",
        "DEATH", "DEBUT", "DELAY", "DEVIL", "DIARY", "DOUBT", "DOZEN", "DRAFT", "DRAIN", "DRAMA",
        "DRAWN", "DRESS", "DRIFT", "DRILL", "DRINK", "DROWN", "EAGER", "EARLY", "EIGHT", "ELDER",
        "ELITE", "EMPTY", "ENEMY", "ENJOY", "ENTER", "ENTRY", "EQUAL", "ERROR", "ESSAY", "EXACT",
        "EXTRA", "FALSE", "FAULT", "FAVOR", "FEAST", "FIBER", "FIFTH", "FIFTY", "FIGHT", "FINAL",
        "FIRST", "FIXED", "FLOOR", "FLUID", "FORTH", "FORUM", "FOUND", "FRONT", "FROZE", "FULLY",
        "FUNNY", "GIVEN", "GLASS", "GLOBE", "GLOVE", "GOING", "GRAIN", "GRANT", "GRAVE", "GREET",
        "GRILL", "GUARD", "GUESS", "GUEST", "GUILT", "HABIT", "HARSH", "HASTE", "HATCH", "HEAVY",
        "HELLO", "HEDGE", "HERBS", "HINGE", "HONOR", "HOTEL", "HUMAN", "HUMOR", "HURRY", "ICING",
        "ISSUE", "ITEMS", "JOINT", "JUDGE", "KEEPS", "KNIFE", "KNOCK", "KNOWN", "LABEL", "LABOR",
        "LARGE", "LASER", "LATER", "LAUGH", "LAYER", "LEARN", "LEASE", "LEAST", "LEAVE", "LEGAL",
        "LEVER", "LIMIT", "LINKS", "LIVED", "LOCAL", "LODGE", "LOGIC", "LOOSE", "LOWER", "LOYAL",
        "LUNCH", "LYRIC", "MAJOR", "MAKER", "MANGO", "MAPLE", "MARRY", "MAYBE", "MAYOR", "MEANS",
        "MEDIA", "MERCY", "MERGE", "MERIT", "MERRY", "METRO", "MICRO", "MINER", "MINOR", "MINUS",
        "MIXER", "MODES", "MOIST", "MONTH", "MORAL", "MOTOR", "MOUTH", "MOVED", "MURAL", "NEEDS",
        "NERVE", "NEVER", "NEWLY", "NOISE", "NOTES", "NOTED", "NYLON", "OCCUR", "OFFER", "OFTEN",
        "OLDER", "ONION", "ORDER", "OTHER", "OUGHT", "OUTER", "OWNER", "OXIDE", "OZONE", "PANEL",
        "PANIC", "PARSE", "PATHS", "PENNY", "PERCH", "PHASE", "PIECE", "PITCH", "PLAIN", "PLAYS",
        "PLAZA", "PLEAD", "PLUCK", "PLUMB", "POETRY", "POLAR", "POUND", "PRESS", "PRICE", "PRINT",
        "PRIOR", "PRONE", "PROOF", "PROSE", "PROUD", "PROVE", "PROXY", "PUNCH", "PUPIL", "QUART",
        "QUERY", "QUOTE", "RAISE", "RALLY", "RANCH", "RAPID", "RATIO", "RAZOR", "REACT", "REBEL",
        "REFER", "REIGN", "RELAX", "RELAY", "REMIX", "RENEW", "REPLY", "RESET", "RHYTHM", "RIVAL",
        "ROBIN", "ROCKY", "ROGER", "ROMAN", "ROOFS", "ROUGH", "ROUTE", "RUINS", "RULER", "RUMOR",
        "RURAL", "SAINT", "SALAD", "SALES", "SALTY", "SANDY", "SAUCE", "SAVED", "SCARE", "SCARF",
        "SCENE", "SCENT", "SCOPE", "SCOUT", "SCRAP", "SCREW", "SEIZE", "SERVE", "SEVEN", "SHAKE",
        "SHALL", "SHAME", "SHARE", "SHARK", "SHARP", "SHEEP", "SHEER", "SHELF", "SHIELD", "SHOCK",
        "SHOOT", "SHOUT", "SHOWN", "SILLY", "SINCE", "SIXTH", "SIXTY", "SIZED", "SKATE", "SKIRT",
        "SLANG", "SLIMY", "SLOPE", "SMALL", "SMELL", "SMOKE", "SNAKE", "SNOWY", "SOBER", "SOLAR",
        "SOLID", "SORRY", "SPARE", "SPEAK", "SPEAR", "SPELL", "SPEND", "SPINE", "SPLIT", "SPRAY",
        "SQUAD", "STAIN", "STAIR", "STAKE", "STALE", "STALL", "STAMP", "STARK", "START", "STATE",
        "STEAD", "STEAK", "STEAL", "STEEP", "STEER", "STERN", "STILL", "STING", "STOOD", "STRAW",
        "STRAY", "STRIP", "STUCK", "STUNT", "SUITE", "SURGE", "SWAMP", "SWEAR", "SWEAT", "SWEEP",
        "SWORD", "SYRUP", "TAKEN", "TALES", "TALLY", "TANGO", "TEARS", "TEETH", "TENTH", "THEIR",
        "THERE", "THESE", "THICK", "THIEF", "THING", "THIRD", "THORN", "THOSE", "THREE", "THREW",
        "THROW", "THUMB", "TIDAL", "TILES", "TIRED", "TOAST", "TONAL", "TORCH", "TOTAL", "TOWEL",
        "TOXIC", "TRADE", "TRASH", "TRIAL", "TRIBE", "TRIED", "TRUCK", "TRULY", "TRUNK", "TUNES",
        "TUTOR", "TWICE", "TWINS", "TWIST", "TYPES", "UNCLE", "UNDER", "UNFIT", "UPSET", "USAGE",
        "USHER", "VALID", "VALVE", "VAULT", "VENUE", "VIDEO", "VIGOR", "VILLA", "VIRAL", "VIRUS",
        "VOTER", "VOWEL", "WAIST", "WAKEN", "WALKS", "WASTE", "WEARY", "WEAVE", "WEDGE", "WEIRD",
        "WHICH", "WHILE", "WHIRL", "WIDEN", "WIDER", "WIDTH", "WIRED", "WITCH", "WOMAN", "WOODS",
        "WORDS", "WORKS", "WORRY", "WORSE", "WORST", "WOULD", "WOUND", "WRATH", "WRONG", "WROTE",
        "YEARS", "YEAST", "YIELD", "ZONES"
    ]).Where(w => w.Length == 5), StringComparer.OrdinalIgnoreCase);

    private sealed class WordleSession
    {
        public required string SecretWord { get; init; }
        public required int MaxAttempts { get; init; }
        public int AttemptsUsed { get; set; }
        public bool IsFinished { get; set; }
    }

    private readonly ConcurrentDictionary<string, WordleSession> _sessions = new();
    private readonly Random _rng = new();

    public static int GetMaxAttempts(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => 6,
        Difficulty.Medium => 6,
        Difficulty.Hard => 5,
        _ => 6
    };

    public WordleDailyInfoResponse GetDailyInfo(Difficulty difficulty = Difficulty.Medium)
    {
        var today = DateTime.UtcNow.Date;
        var dateKey = today.ToString("yyyy-MM-dd");
        var epoch = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var puzzleNumber = Math.Max(1, (today - epoch).Days + 1);
        var sessionId = $"daily-{dateKey}-{difficulty}";
        return new WordleDailyInfoResponse(dateKey, sessionId, 5, GetMaxAttempts(difficulty), puzzleNumber);
    }

    public WordlePracticeStartResponse StartPractice(Difficulty difficulty)
    {
        var sessionId = $"practice-{Guid.NewGuid():N}";
        var secret = AnswerWords[_rng.Next(AnswerWords.Length)];
        var maxAttempts = GetMaxAttempts(difficulty);
        _sessions[sessionId] = new WordleSession
        {
            SecretWord = secret,
            MaxAttempts = maxAttempts
        };
        return new WordlePracticeStartResponse(sessionId, 5, maxAttempts, difficulty);
    }

    public WordleGuessResponse SubmitGuess(WordleGuessRequest request)
    {
        var guess = (request.Guess ?? string.Empty).Trim().ToUpperInvariant();
        if (guess.Length != 5 || !guess.All(char.IsLetter))
        {
            return new WordleGuessResponse(false, "Please enter a 5-letter word.", [], false, false, 0, GetMaxAttempts(request.Difficulty), null);
        }

        if (!ValidDictionary.Contains(guess))
        {
            return new WordleGuessResponse(false, "Not in word list — try another 5-letter word.", [], false, false, 0, GetMaxAttempts(request.Difficulty), null);
        }

        var session = _sessions.GetOrAdd(request.SessionId, id =>
        {
            var secret = request.IsDaily ? GetDailyWord() : AnswerWords[_rng.Next(AnswerWords.Length)];
            return new WordleSession
            {
                SecretWord = secret,
                MaxAttempts = GetMaxAttempts(request.Difficulty)
            };
        });

        lock (session)
        {
            if (session.IsFinished)
            {
                return new WordleGuessResponse(false, "This game is already finished. Start a new one!", [], false, true, session.AttemptsUsed, session.MaxAttempts, session.SecretWord);
            }

            session.AttemptsUsed++;
            var letters = EvaluateGuess(guess, session.SecretWord);
            var isWon = guess == session.SecretWord;
            var isGameOver = isWon || session.AttemptsUsed >= session.MaxAttempts;
            if (isGameOver) session.IsFinished = true;

            return new WordleGuessResponse(
                true,
                null,
                letters,
                isWon,
                isGameOver,
                session.AttemptsUsed,
                session.MaxAttempts,
                isGameOver ? session.SecretWord : null
            );
        }
    }

    private static string GetDailyWord()
    {
        var dayIndex = (int)(DateTime.UtcNow.Date - new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalDays;
        var idx = Math.Abs(dayIndex) % AnswerWords.Length;
        return AnswerWords[idx];
    }

    private static List<LetterResultDto> EvaluateGuess(string guess, string secret)
    {
        var states = new LetterState[5];
        var remaining = new Dictionary<char, int>();

        for (var i = 0; i < 5; i++)
        {
            if (guess[i] == secret[i])
            {
                states[i] = LetterState.Correct;
            }
            else
            {
                remaining[secret[i]] = remaining.GetValueOrDefault(secret[i]) + 1;
            }
        }

        for (var i = 0; i < 5; i++)
        {
            if (states[i] == LetterState.Correct) continue;
            if (remaining.TryGetValue(guess[i], out var count) && count > 0)
            {
                states[i] = LetterState.Present;
                remaining[guess[i]] = count - 1;
            }
            else
            {
                states[i] = LetterState.Absent;
            }
        }

        return Enumerable.Range(0, 5)
            .Select(i => new LetterResultDto(guess[i], states[i]))
            .ToList();
    }
}
