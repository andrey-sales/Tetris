using Microsoft.Xna.Framework;
using Tetris.Gameplay;

namespace Tetris.Tests;

public class TetrominoTests
{
    public static IEnumerable<object[]> Shapes => Tetromino.All.Select(shape => new object[] { shape.Name });

    static Tetromino Find(char name) => Tetromino.All.Single(shape => shape.Name == name);

    [Theory]
    [MemberData(nameof(Shapes))]
    public void TodaRotacaoTemQuatroBlocosDentroDaCaixa(char name)
    {
        Tetromino shape = Find(name);
        for (int rotation = 0; rotation < Tetromino.Rotations; rotation++)
        {
            Point[] cells = shape.CellsAt(rotation).ToArray();
            Assert.Equal(4, cells.Distinct().Count());
            Assert.All(cells, cell => Assert.True(cell.X >= 0 && cell.X < shape.Size && cell.Y >= 0 && cell.Y < shape.Size));
        }
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void QuatroGirosVoltamAoComeco(char name)
    {
        var start = new Piece(Find(name), new Point(3, 5));
        Piece piece = start;
        for (int i = 0; i < 4; i++)
            piece = piece.Rotated(1, 0);
        Assert.Equal((start.Position, start.Rotation), (piece.Position, piece.Rotation));
    }

    [Theory]
    [InlineData('T', 0, 1, "0,0 -1,0 -1,-1 0,2 -1,2")]
    [InlineData('T', 1, 2, "0,0 1,0 1,1 0,-2 1,-2")]
    [InlineData('T', 3, 0, "0,0 -1,0 -1,1 0,-2 -1,-2")]
    [InlineData('I', 0, 1, "0,0 -2,0 1,0 -2,1 1,-2")]
    [InlineData('I', 1, 2, "0,0 -1,0 2,0 -1,-2 2,1")]
    [InlineData('I', 2, 3, "0,0 2,0 -1,0 2,-1 -1,2")]
    [InlineData('I', 3, 0, "0,0 1,0 -2,0 1,2 -2,-1")]
    public void AjustesDeGiroSeguemATabelaPadrao(char name, int from, int to, string expected)
    {
        Tetromino shape = Find(name);
        IEnumerable<string> kicks = Enumerable.Range(0, shape.KickCount)
            .Select(attempt => shape.Kick(from, to, attempt))
            .Select(kick => kick.X + "," + kick.Y);
        Assert.Equal(expected, string.Join(" ", kicks));
    }

    [Fact]
    public void CadaSeteSorteiosTrazemAsSetePecas()
    {
        var bag = new PieceBag(new Random(7));
        for (int round = 0; round < 20; round++)
        {
            var drawn = new HashSet<Tetromino>();
            for (int i = 0; i < Tetromino.All.Length; i++)
            {
                Tetromino preview = bag.Peek(0);
                Tetromino taken = bag.Take();
                Assert.Same(preview, taken);
                drawn.Add(taken);
            }
            Assert.Equal(Tetromino.All.Length, drawn.Count);
        }
    }
}
