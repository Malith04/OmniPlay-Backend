namespace PlayVerse.Application.Services;

public static class BoardGameEngine
{
    private static readonly int[][] TicTacToeLines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],
        [0, 3, 6], [1, 4, 7], [2, 5, 8],
        [0, 4, 8], [2, 4, 6]
    ];

    public static (string? Winner, int[]? WinningLine, bool IsDraw) EvaluateTicTacToe(string[] board)
    {
        foreach (var line in TicTacToeLines)
        {
            var a = board[line[0]];
            if (!string.IsNullOrEmpty(a) && a == board[line[1]] && a == board[line[2]])
            {
                return (a, line, false);
            }
        }

        var isDraw = board.All(cell => !string.IsNullOrEmpty(cell));
        return (null, null, isDraw);
    }

    public static (int TargetIndex, bool Success) DropConnectFourDisc(string[] board, int col, string symbol, int rows = 6, int cols = 7)
    {
        if (col < 0 || col >= cols) return (-1, false);
        for (var r = rows - 1; r >= 0; r--)
        {
            var idx = r * cols + col;
            if (string.IsNullOrEmpty(board[idx]))
            {
                board[idx] = symbol;
                return (idx, true);
            }
        }
        return (-1, false);
    }

    public static (string? Winner, int[]? WinningLine, bool IsDraw) EvaluateConnectFour(string[] board, int rows = 6, int cols = 7)
    {
        int[][] directions = [[0, 1], [1, 0], [1, 1], [1, -1]];

        for (var r = 0; r < rows; r++)
        {
            for (var c = 0; c < cols; c++)
            {
                var cell = board[r * cols + c];
                if (string.IsNullOrEmpty(cell)) continue;

                foreach (var dir in directions)
                {
                    var line = new int[4];
                    var matched = true;
                    for (var k = 0; k < 4; k++)
                    {
                        var nr = r + dir[0] * k;
                        var nc = c + dir[1] * k;
                        if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || board[nr * cols + nc] != cell)
                        {
                            matched = false;
                            break;
                        }
                        line[k] = nr * cols + nc;
                    }

                    if (matched) return (cell, line, false);
                }
            }
        }

        var isDraw = board.All(cell => !string.IsNullOrEmpty(cell));
        return (null, null, isDraw);
    }
}
