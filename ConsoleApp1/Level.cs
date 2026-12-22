namespace ConsoleApp1;

public class Level
{
    private readonly char[,] gameField;
    public string Name { get; }
    public int Width { get; }
    public int Height { get; }


    public Level(string name, int width, int height)
    {
        Name = name;

        Width = width;

        Height = height;

        gameField = new char[height, width];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                gameField[y, x] = '.';
            }
        }
    }


    public char GetCell(int x, int y)
    {
        return gameField[Height - 1 - y, x];
    }

    public void SetCell(int x, int y, char value)
    {
        gameField[Height - 1 - y, x] = value;
    }


    public override string ToString()
    {
        var lines = new string[Height];

        for (var y = 0; y < Height; y++)
        {
            var chars = new char[Width];

            for (var x = 0; x < Width; x++)
            {
                chars[x] = gameField[y, x];
            }

            lines[y] = new string(chars);
        }

        return string.Join(Environment.NewLine, lines);
    }

    
}
