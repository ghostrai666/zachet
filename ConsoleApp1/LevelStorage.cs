namespace ConsoleApp1;

public class LevelStorage
{
    private readonly string levelsDirectory;

    public List<Level> Levels = new();

    public LevelStorage(string rootDirectory)
    {
        levelsDirectory = Path.Combine(rootDirectory, "levels");

        if (Directory.Exists(levelsDirectory))
        {
            var files = Directory.GetFiles(levelsDirectory, "*.txt");

            foreach (var file in files)
            {
                var name = Path.GetFileNameWithoutExtension(file)!;

                Levels.Add(Load(name));
            }
        }
    }

    public void Save(Level level)
    {
        Directory.CreateDirectory(levelsDirectory);

        var text = "";

        for (var y = level.Height - 1; y >= 0; y--)
        {
            for (var x = 0; x < level.Width; x++)
            {
                text += level.GetCell(x, y);
            }

            text += Environment.NewLine;
        }

        File.WriteAllText(GetPath(level.Name), text);
    }

    public Level Load(string name)
    {
        var lines = File.ReadAllLines(GetPath(name));
        var level = new Level(name, lines[0].Length, lines.Length);

        for (var y = 0; y < level.Height; y++)
        {
            for (var x = 0; x < level.Width; x++)
            {
                level.SetCell(x, level.Height - 1 - y, lines[y][x]);
            }
        }

        return level;
    }

    public void Delete(string name)
    {
        File.Delete(GetPath(name));
    }

    private string GetPath(string name) => Path.Combine(levelsDirectory, name + ".txt");
}
