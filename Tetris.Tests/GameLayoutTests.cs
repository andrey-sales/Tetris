using Microsoft.Xna.Framework;
using Tetris.UI;

namespace Tetris.Tests;

public class GameLayoutTests
{
    [Theory]
    [InlineData(1920, 1080)]
    [InlineData(844, 390)]
    [InlineData(768, 1024)]
    [InlineData(375, 667)]
    [InlineData(390, 844)]
    [InlineData(360, 900)]
    public void NadaSaiDaTelaNemSeSobrepoe(int width, int height)
    {
        GameLayout layout = GameLayout.For(width, height);
        var screen = new Rectangle(0, 0, layout.Width, layout.Height);
        var areas = new List<Rectangle>
        {
            layout.BoardArea, layout.HoldPanel, layout.StatsPanel, layout.NextPanel, layout.PauseButton,
        };
        areas.AddRange(layout.Pads.Select(pad => pad.Bounds));

        for (int i = 0; i < areas.Count; i++)
        {
            Assert.True(screen.Contains(areas[i]));
            for (int j = i + 1; j < areas.Count; j++)
                Assert.False(areas[i].Intersects(areas[j]));
        }
    }
}
