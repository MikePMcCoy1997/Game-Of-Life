using GameOfLife.Core.Interfaces;
using System.Text.Json;

public class GameOfLifeService : IGameOfLifeService
{
    public bool[][] GetNextState(bool[][] current)
    {
        int rows = current.Length;
        int cols = current[0].Length;

        var next = CreateEmpty(rows, cols);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int liveNeighbors = CountLiveNeighbors(current, r, c);

                if (current[r][c])
                {
                    next[r][c] = liveNeighbors == 2 || liveNeighbors == 3;
                }
                else
                {
                    next[r][c] = liveNeighbors == 3;
                }
            }
        }

        return next;
    }

    public bool[][] GetNthState(bool[][] initial, int n)
    {
        var state = initial;

        for (int i = 0; i < n; i++)
        {
            state = GetNextState(state);
        }

        return state;
    }

    public bool[][] GetFinalState(bool[][] initial, int maxIterations = 1000)
    {
        var seen = new HashSet<string>();
        var state = initial;

        for (int i = 0; i < maxIterations; i++)
        {
            var serialized = Serialize(state);

            if (seen.Contains(serialized))
                throw new GameOfLife.Core.Exceptions.CycleDetectedException("Cycle detected - no stable state reached.");

            seen.Add(serialized);

            var next = GetNextState(state);

            if (AreEqual(state, next))
                return next;

            state = next;
        }

        throw new GameOfLife.Core.Exceptions.MaxIterationsExceededException("Max iterations reached without stabilization.");
    }

    private int CountLiveNeighbors(bool[][] grid, int row, int col)
    {
        int count = 0;

        for (int r = row - 1; r <= row + 1; r++)
        {
            for (int c = col - 1; c <= col + 1; c++)
            {
                if (r == row && c == col) continue;

                if (r >= 0 && r < grid.Length &&
                    c >= 0 && c < grid[0].Length &&
                    grid[r][c])
                {
                    count++;
                }
            }
        }

        return count;
    }

    private bool[][] CreateEmpty(int rows, int cols)
    {
        var grid = new bool[rows][];
        for (int i = 0; i < rows; i++)
            grid[i] = new bool[cols];

        return grid;
    }

    private bool AreEqual(bool[][] a, bool[][] b)
    {
        for (int i = 0; i < a.Length; i++)
        {
            for (int j = 0; j < a[0].Length; j++)
            {
                if (a[i][j] != b[i][j])
                    return false;
            }
        }
        return true;
    }

    private string Serialize(bool[][] state)
    {
        return JsonSerializer.Serialize(state);
    }
}