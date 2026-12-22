namespace ConsoleApp1.Tests;

public class LevelTests
{
    [Fact]
    public void NewLevel_IsFilledWithDots()
    {
        var level = new Level("testLevel", 2, 2);

        Assert.Equal('.', level.GetCell(0, 0));
        Assert.Equal('.', level.GetCell(1, 0));
        Assert.Equal('.', level.GetCell(0, 1));
        Assert.Equal('.', level.GetCell(1, 1));
    }

    [Fact]
    public void SetCell_PlacesSymbol()
    {
        var level = new Level("room", 3, 2);

        level.SetCell(2, 0, '#');

        Assert.Equal('#', level.GetCell(2, 0));
    }
}
